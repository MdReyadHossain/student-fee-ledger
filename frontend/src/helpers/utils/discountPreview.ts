export interface CoursePreviewInput {
    courseId: number;
    courseName: string;
    fee: number;
}

export interface CoursePreviewAllocation extends CoursePreviewInput {
    discount: number;
    payable: number;
}

export interface DiscountPreviewResult {
    totalFee: number;
    totalDiscount: number;
    totalPayable: number;
    courses: CoursePreviewAllocation[];
}

export function roundHalfUp(value: number): number {
    return Math.floor(value + 0.5);
}

export function calculateDiscountPreview(courses: CoursePreviewInput[], discountPercent: number): DiscountPreviewResult {
    if (!courses.length) {
        return { totalFee: 0, totalDiscount: 0, totalPayable: 0, courses: [] };
    }

    const clampedPercent = Number.isFinite(discountPercent) ? Math.max(0, Math.min(100, discountPercent)) : 0;
    const totalFee = courses.reduce((sum, c) => sum + c.fee, 0);
    const totalDiscount = roundHalfUp((totalFee * clampedPercent) / 100);
    const totalPayable = totalFee - totalDiscount;

    const discounts = new Array<number>(courses.length).fill(0);
    let allocatedBeforeLast = 0;

    for (let i = 0; i < courses.length - 1; i++) {
        discounts[i] = roundHalfUp((courses[i].fee * clampedPercent) / 100);
        allocatedBeforeLast += discounts[i];
    }

    const lastIdx = courses.length - 1;
    const lastDiscount = totalDiscount - allocatedBeforeLast;
    const lastFee = courses[lastIdx].fee;

    if (lastDiscount < 0) {
        let deficit = -lastDiscount;
        discounts[lastIdx] = 0;
        for (let i = lastIdx - 1; i >= 0 && deficit > 0; i--) {
            const take = Math.min(discounts[i], deficit);
            discounts[i] -= take;
            deficit -= take;
        }
    } else if (lastDiscount > lastFee) {
        let overflow = lastDiscount - lastFee;
        discounts[lastIdx] = lastFee;
        for (let i = lastIdx - 1; i >= 0 && overflow > 0; i--) {
            const capacity = courses[i].fee - discounts[i];
            const add = Math.min(capacity, overflow);
            discounts[i] += add;
            overflow -= add;
        }
    } else {
        discounts[lastIdx] = lastDiscount;
    }

    return {
        totalFee,
        totalDiscount,
        totalPayable,
        courses: courses.map((course, idx) => ({
            ...course,
            discount: discounts[idx],
            payable: course.fee - discounts[idx],
        })),
    };
}
