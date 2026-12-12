# DECISIONS.md

This document explains the decisions I made where the assignment brief
does not give a complete answer or leaves the implementation approach
open. I have kept the decisions practical and focused on keeping student
balances and payment records correct.

## 1. Student and Enrollment Relationship

**What is unclear:** The brief says a student joins a program and
selects one or more courses, but it does not say whether the same
student can join another program later.

**Decision:** I will represent each enrollment as a `Student` record linked to one `Program` and one enrolled `Branch`, with the student's selected courses stored in `StudentCourses` and a unique constraint on `(Mobile, ProgramId)`. A student (identified by mobile number) can still enroll in multiple different programs over time, with each program enrollment tracked independently.

**Reason:** Training institutes track fees, discounts, installments, and due balances separately per program enrollment. Keeping a dedicated enrollment record per student-program pair with a separate `StudentCourses` breakdown simplifies course-level ledger calculations while still allowing the same student to join additional programs later.

## 2. Duplicate Enrollment

**What is unclear:** The brief does not say whether a student can enroll
in the same program more than once.

**Decision:** I will not allow the same student (identified by mobile
number) to enroll in the same program more than once, returning a
conflict error (`409 Conflict`) if attempted.

**Reason:** This helps prevent accidental duplicate registrations and
duplicate fee records. If the student needs to join the program again in
the future, the business rule can be reviewed to support a new intake or
batch separately.

## 3. Discount Allocation

**What is unclear:** The brief explains how to calculate the total
discount, but it does not explain how to show that discount against each
course.

**Decision:** I will calculate the total discount first, using the rule
in the brief (`RoundHalfUp`). Then I will distribute it across the
selected courses in proportion to each course's fee. If rounding leaves a
small difference, I will adjust and safely clamp the allocations (for
example, when a course has `0 BDT` fee) so no course has a negative or
excessive discount and their sum exactly matches the calculated total
discount.

**Reason:** This keeps the course-wise figures consistent with the total
payable amount and avoids rounding differences in the student's account.

## 4. Keeping the Original Course Fee

**What is unclear:** The brief says that changing a course fee must not
affect existing students, but it does not describe how to store the old
fee.

**Decision:** When a student enrolls, I will save a copy of each
selected course's fee in that enrollment. The payable amount and
discount will also be saved as part of the enrollment's financial
details.

**Reason:** The student's account should be based on the fee agreed at
the time of enrollment, not on the latest course fee. This protects old
records when an admin changes a fee later.

## 5. Handling Payments at the Same Time

**What is unclear:** The brief requires the system to prevent payments
above the due amount, even when several cashiers try to collect money
for the same student at the same time. It does not specify the technical
approach.

**Decision:** I will use a database transaction and PostgreSQL row-level
locking (`SELECT ... FOR UPDATE`) when processing a payment. The system
will lock the student enrollment row first, calculate the latest due
amount, validate the payment, lock the branch receipt counter row, and
save the payment before releasing the locks.

**Reason:** This makes sure that two cashiers cannot both use the same
old due amount and collect more than the student owes. The protection is
handled by the database, so it also works when more than one application
instance is running.

## 6. Branch-wise Receipt Number Generation

**What is unclear:** The brief requires each branch to have a unique,
sequential 10-digit receipt number with no gaps, but it does not specify
how the number should be generated.

**Decision:** I will keep a separate receipt counter for each branch.
The counter will be updated in the same database transaction as the
payment. I will use a three-digit branch code followed by a seven-digit
sequence number, subject to the available branch-code range.

**Reason:** A normal database sequence can leave gaps when a transaction
fails or rolls back. Keeping the counter update in the payment
transaction means the counter update also rolls back if the payment is
not saved. A committed receipt number will not be reused, including
after a reversal.

## 7. Payment Reversal and History

**What is unclear:** The brief says that payments must not be deleted or
edited and must be reversed instead. It does not define the full data
structure for a reversal.

**Decision:** I will keep the original payment unchanged and create a
separate reversal record linked to it. The reversal will store its
reason and the time it was made. A payment can only be reversed once.

**Reason:** This keeps a clear history of what was received and what was
later reversed. It also makes it easier to check a student's account and
investigate mistakes.

## 8. Daily Collection Report

**What is unclear:** The brief explains which day a payment and a
reversal belong to, but it does not say exactly how the report should
present the totals.

**Decision:** I will show three summary values in the daily report—Total
Collected (gross collection), Total Reversed (total reversals), and Net
Collection—along with itemized payment and reversal lists. Payments will
be counted on their received date, while reversals will be counted on the
date they were made. A reversal will be reported under the branch that
originally received the payment.

**Reason:** This makes daily cash reconciliation easier and follows the
reporting rules in the brief. A reversal made today will not change the
report for the day the original payment was received.

## 9. Redis Caching

**What is unclear:** The brief requires Redis but leaves it up to me to
decide what should be stored there.

**Decision:** I will use Redis to cache master data that is read often
and changes less frequently, specifically the branch list and
program/course catalog (as well as short-lived idempotency tracking for
duplicate submission protection). I will not use Redis as the source of
truth for payment records or due calculations. When a branch, program, or
course fee changes, I will invalidate the related cache.

**Reason:** Caching these lists can reduce repeated database reads.
Keeping financial calculations in PostgreSQL avoids relying on an
outdated cached balance when a payment is being processed.

## 10. Date and Time Handling

**What is unclear:** The brief requires Bangladesh time for reports and
the UI, even if the server or cashier's computer uses another time zone.
It does not prescribe how timestamps should be stored.

**Decision:** I will store timestamps in UTC and convert them to
`Asia/Dhaka` when validating dates, preparing daily reports, and showing
dates in the UI. If the cashier does not provide a payment time, the
server's current time will be used. The backend will reject a received
time that is in the future according to Bangladesh time.

**Reason:** Using one storage standard avoids confusion between servers
and devices in different time zones. Converting to Bangladesh time in
the relevant places keeps daily reports consistent with the assignment.

## 11. Preventing Duplicate Requests

**What is unclear:** The brief says that quickly clicking the payment or
reversal button twice must not create two records. It does not describe
how to handle retries or repeated requests from the client.

**Decision:** In the UI, I will disable the submit button while a
request is being processed and show a loading state. On the backend, I
will use an `Idempotency-Key` request header tracked in Redis (blocking
concurrent duplicate in-flight requests and returning cached responses on
retries), backed by PostgreSQL row locks and database uniqueness
constraints (such as the unique payment reversal constraint on each
payment) so the same financial mutation cannot be processed twice even if
Redis is unavailable.

**Reason:** Disabling a button helps with normal double-clicks, but it
cannot protect against network retries or repeated requests from another
client. Backend protection is needed to prevent duplicate financial
records.

------------------------------------------------------------------------

## Production considerations

The assignment says that login is not required, so I will keep
authentication outside the scope of this implementation. In a production
system, I would add user authentication, role-based permissions, and
branch-level access checks so that each cashier can only perform actions
they are allowed to make.

I would also add proper audit logging, monitoring, automated database
backups, and load testing before using the system in a real training
institute.
