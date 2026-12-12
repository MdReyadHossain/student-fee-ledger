# AI Usage

I used ChatGPT as a helper during this assignment. It helped me
understand the requirements, think through possible solutions, and work
through some development problems. I reviewed its suggestions and made
the final decisions myself.

## Where I Used AI

-   **Database design:** I discussed possible relationships between
    students, enrollments, courses, payments, and reversals.
-   **Payment logic:** I used it to explore due calculations and safe
    ways to handle payments.
-   **Receipt generation:** I discussed options for generating
    sequential receipt numbers for each branch.
-   **API and frontend development:** I used it for code examples,
    implementation suggestions, and debugging help.

## Issues I Checked

AI suggestions are not always correct or complete. For example, a normal
database sequence can leave gaps when a transaction is rolled back, so
it may not meet the assignment's gapless receipt requirement. I also
checked suggestions for handling payments at the same time, because
application-level validation alone cannot safely handle requests from
multiple cashiers or application instances.

## How I Verified the Results

I compared the suggestions with the assignment requirements, reviewed
the code, and checked the database transaction and locking approach. I
also tested important cases, including payments above the due amount,
repeated submissions, reversals, and date handling.

I did not treat AI-generated output as final without review. I adjusted
suggestions where needed and take responsibility for the final code and
technical decisions.
