using System;
using System.Collections.Generic;
using System.Linq;
using backend.Helpers.Exceptions;

namespace backend.Helpers.Utils
{
    public sealed record CourseDiscountAllocation(
        long CourseId,
        string CourseName,
        int Fee,
        int Discount,
        int Payable);

    public sealed record DiscountCalculationResult(
        decimal DiscountPercent,
        int TotalFee,
        int TotalDiscount,
        int TotalPayable,
        IReadOnlyList<CourseDiscountAllocation> Courses);

    public static class DiscountCalculator
    {
        public static DiscountCalculationResult Calculate(
            IReadOnlyList<(long CourseId, string CourseName, int Fee)> courses,
            decimal discountPercent)
        {
            if (courses is null || courses.Count == 0)
            {
                throw new BadRequestException("At least one course must be selected.", new Dictionary<string, string[]>
                {
                    ["courseIds"] = new[] { "At least one course must be selected." }
                });
            }

            if (discountPercent < 0m || discountPercent > 100m)
            {
                throw new BadRequestException("Discount percentage must be between 0 and 100.", new Dictionary<string, string[]>
                {
                    ["discountPercent"] = new[] { "Discount percentage must be between 0 and 100." }
                });
            }

            if (decimal.Round(discountPercent, 2) != discountPercent)
            {
                throw new BadRequestException("Discount percentage can have at most 2 decimal places.", new Dictionary<string, string[]>
                {
                    ["discountPercent"] = new[] { "Discount percentage can have at most 2 decimal places." }
                });
            }

            var totalFee = courses.Sum(c => c.Fee);
            var totalDiscount = RoundHalfUp((totalFee * discountPercent) / 100m);
            var totalPayable = totalFee - totalDiscount;

            var discounts = new int[courses.Count];
            var allocatedBeforeLast = 0;

            for (var i = 0; i < courses.Count - 1; i++)
            {
                discounts[i] = RoundHalfUp((courses[i].Fee * discountPercent) / 100m);
                allocatedBeforeLast += discounts[i];
            }

            // Assign remaining discount to the last course and clamp if edge-case rounding overflows/underflows it
            var lastIdx = courses.Count - 1;
            var lastDiscount = totalDiscount - allocatedBeforeLast;
            var lastFee = courses[lastIdx].Fee;

            if (lastDiscount < 0)
            {
                var deficit = -lastDiscount;
                discounts[lastIdx] = 0;
                for (var i = lastIdx - 1; i >= 0 && deficit > 0; i--)
                {
                    var take = Math.Min(discounts[i], deficit);
                    discounts[i] -= take;
                    deficit -= take;
                }
            }
            else if (lastDiscount > lastFee)
            {
                var overflow = lastDiscount - lastFee;
                discounts[lastIdx] = lastFee;
                for (var i = lastIdx - 1; i >= 0 && overflow > 0; i--)
                {
                    var capacity = courses[i].Fee - discounts[i];
                    var add = Math.Min(capacity, overflow);
                    discounts[i] += add;
                    overflow -= add;
                }
            }
            else
            {
                discounts[lastIdx] = lastDiscount;
            }

            var allocations = new List<CourseDiscountAllocation>(courses.Count);
            for (var i = 0; i < courses.Count; i++)
            {
                var course = courses[i];
                var discount = discounts[i];
                allocations.Add(new CourseDiscountAllocation(
                    course.CourseId,
                    course.CourseName,
                    course.Fee,
                    discount,
                    course.Fee - discount));
            }

            return new DiscountCalculationResult(
                discountPercent,
                totalFee,
                totalDiscount,
                totalPayable,
                allocations);
        }

        public static int RoundHalfUp(decimal value)
        {
            return (int)Math.Round(value, 0, MidpointRounding.AwayFromZero);
        }
    }
}
