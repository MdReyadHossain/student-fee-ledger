import { describe, expect, it } from 'vitest';
import { calculateDiscountPreview, roundHalfUp } from '../helpers/utils/discountPreview';

describe('discountPreview', () => {
    it('rounds halfway values up (87.5 -> 88)', () => {
        expect(roundHalfUp(87.5)).toBe(88);
        expect(roundHalfUp(87.49)).toBe(87);
    });

    it('allocates course discounts matching totalDiscount and totalPayable', () => {
        const result = calculateDiscountPreview(
            [
                { courseId: 1, courseName: 'A', fee: 333 },
                { courseId: 2, courseName: 'B', fee: 333 },
                { courseId: 3, courseName: 'C', fee: 334 },
            ],
            12.5
        );

        expect(result.totalFee).toBe(1000);
        expect(result.totalDiscount).toBe(125);
        expect(result.totalPayable).toBe(875);
        expect(result.courses.reduce((s, c) => s + c.discount, 0)).toBe(125);
        expect(result.courses.reduce((s, c) => s + c.payable, 0)).toBe(875);
    });

    it('clamps overflow when last course has zero fee', () => {
        const result = calculateDiscountPreview(
            [
                { courseId: 1, courseName: 'Paid 1', fee: 101 },
                { courseId: 2, courseName: 'Paid 2', fee: 101 },
                { courseId: 3, courseName: 'Free', fee: 0 },
            ],
            50
        );

        expect(result.totalDiscount).toBe(101);
        expect(result.courses[2].payable).toBe(0);
        expect(result.courses.reduce((s, c) => s + c.discount, 0)).toBe(101);
    });
});
