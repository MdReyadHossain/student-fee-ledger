using backend.Helpers.Exceptions;
using backend.Helpers.Utils;

namespace StudentFeeLedger.Tests;

public class DiscountCalculatorTests
{
    [Theory]
    [InlineData(87.5, 88)]
    [InlineData(87.49, 87)]
    [InlineData(0.5, 1)]
    [InlineData(12.5, 13)]
    public void RoundHalfUp_RoundsHalfwayValuesAwayFromZero(decimal input, int expected)
    {
        Assert.Equal(expected, DiscountCalculator.RoundHalfUp(input));
    }

    [Fact]
    public void Calculate_ComputesTotalDiscountAndAllocatesAcrossCoursesExactly()
    {
        var courses = new List<(long, string, int)>
        {
            (1, "Course A", 333),
            (2, "Course B", 333),
            (3, "Course C", 334)
        };

        var result = DiscountCalculator.Calculate(courses, 12.50m);

        // 1000 * 12.5% = 125
        Assert.Equal(1000, result.TotalFee);
        Assert.Equal(125, result.TotalDiscount);
        Assert.Equal(875, result.TotalPayable);

        // Sum of course discounts and payables must match totals exactly
        Assert.Equal(result.TotalDiscount, result.Courses.Sum(c => c.Discount));
        Assert.Equal(result.TotalPayable, result.Courses.Sum(c => c.Payable));
        Assert.All(result.Courses, c => Assert.Equal(c.Fee - c.Discount, c.Payable));
    }

    [Fact]
    public void Calculate_HandlesZeroFeeLastCourseWithoutNegativePayable()
    {
        var courses = new List<(long, string, int)>
        {
            (1, "Paid Course 1", 101),
            (2, "Paid Course 2", 101),
            (3, "Free Orientation", 0)
        };

        // 202 * 50% = 101; 101 * 50% = 50.5 -> 51 each for first two (sum = 102 > 101!)
        var result = DiscountCalculator.Calculate(courses, 50m);

        Assert.Equal(202, result.TotalFee);
        Assert.Equal(101, result.TotalDiscount);
        Assert.Equal(101, result.TotalPayable);
        Assert.Equal(101, result.Courses.Sum(c => c.Discount));
        Assert.All(result.Courses, c =>
        {
            Assert.InRange(c.Discount, 0, c.Fee);
            Assert.InRange(c.Payable, 0, c.Fee);
        });
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(100.01)]
    [InlineData(10.123)]
    public void Calculate_ThrowsBadRequestOnInvalidDiscountPercent(decimal discountPercent)
    {
        var courses = new List<(long, string, int)> { (1, "Course A", 1000) };

        Assert.Throws<BadRequestException>(() => DiscountCalculator.Calculate(courses, discountPercent));
    }
}
