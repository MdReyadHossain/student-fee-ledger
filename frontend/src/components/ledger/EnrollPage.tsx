import React, { useEffect, useMemo, useState } from 'react';
import { useDispatch, useSelector } from 'react-redux';
import { Link as RouterLink } from 'react-router-dom';
import {
    Alert,
    Box,
    Button,
    Card,
    CardContent,
    Checkbox,
    Divider,
    FormControl,
    FormControlLabel,
    FormGroup,
    Grid,
    InputLabel,
    MenuItem,
    Select,
    Stack,
    Table,
    TableBody,
    TableCell,
    TableHead,
    TableRow,
    TextField,
    Typography,
} from '@mui/material';
import { formatBdt } from '@/helpers/utils/dhakaTime';
import { calculateDiscountPreview } from '@/helpers/utils/discountPreview';
import { selectActiveBranch } from '@/state/features/branches/branchesSelector';
import { selectProgramsState } from '@/state/features/programs/programsSelector';
import { getPrograms } from '@/state/features/programs/programsSlice';
import { selectStudentsState } from '@/state/features/students/studentsSelector';
import { enrollStudent, resetEnrollStudent } from '@/state/features/students/studentsSlice';
import { AppDispatch } from '@/state/store';

const EnrollPage: React.FC = () => {
    const dispatch = useDispatch<AppDispatch>();
    const activeBranch = useSelector(selectActiveBranch);
    const { programList } = useSelector(selectProgramsState);
    const { enrollStudent: enrollState } = useSelector(selectStudentsState);

    const [name, setName] = useState('');
    const [mobile, setMobile] = useState('');
    const [programId, setProgramId] = useState<string>('');
    const [selectedCourseIds, setSelectedCourseIds] = useState<number[]>([]);
    const [discountPercent, setDiscountPercent] = useState('0');
    const [formError, setFormError] = useState('');

    useEffect(() => {
        dispatch(getPrograms());
        return () => {
            dispatch(resetEnrollStudent());
        };
    }, [dispatch]);

    const selectedProgram = useMemo(
        () => programList.data.find((p) => String(p.id) === programId) ?? null,
        [programList.data, programId]
    );

    const handleProgramChange = (newProgramId: string) => {
        setProgramId(newProgramId);
        setSelectedCourseIds([]);
    };

    const handleToggleCourse = (courseId: number) => {
        setSelectedCourseIds((prev) =>
            prev.includes(courseId) ? prev.filter((id) => id !== courseId) : [...prev, courseId]
        );
    };

    const preview = useMemo(() => {
        if (!selectedProgram) return null;
        const chosen = selectedProgram.courses
            .filter((c) => selectedCourseIds.includes(c.id))
            .map((c) => ({ courseId: c.id, courseName: c.name, fee: c.fee }));
        const pct = Number(discountPercent);
        return calculateDiscountPreview(chosen, Number.isFinite(pct) ? pct : 0);
    }, [selectedProgram, selectedCourseIds, discountPercent]);

    const handleSubmit = (e: React.FormEvent) => {
        e.preventDefault();
        setFormError('');

        if (!activeBranch) {
            setFormError('Please select an active branch from the top bar first.');
            return;
        }
        if (!name.trim()) {
            setFormError('Student Name is required.');
            return;
        }
        if (!mobile.trim()) {
            setFormError('Mobile Number is required.');
            return;
        }
        if (!selectedProgram) {
            setFormError('Please select a Program.');
            return;
        }
        if (selectedCourseIds.length === 0) {
            setFormError('Please select at least 1 course.');
            return;
        }

        const pct = Number(discountPercent);
        if (!Number.isFinite(pct) || pct < 0 || pct > 100) {
            setFormError('Discount Percentage must be between 0 and 100.');
            return;
        }

        dispatch(
            enrollStudent({
                name: name.trim(),
                mobile: mobile.trim(),
                branchId: activeBranch.id,
                programId: selectedProgram.id,
                courseIds: selectedCourseIds,
                discountPercent: Math.round(pct * 100) / 100,
            })
        );
    };

    const handleEnrollAnother = () => {
        dispatch(resetEnrollStudent());
        setName('');
        setMobile('');
        setProgramId('');
        setSelectedCourseIds([]);
        setDiscountPercent('0');
        setFormError('');
    };

    if (enrollState.isSuccess && enrollState.data) {
        const student = enrollState.data;
        return (
            <Card sx={{ maxWidth: 850, mx: 'auto' }}>
                <CardContent>
                    <Alert severity="success" sx={{ mb: 3 }}>
                        Student <strong>{student.name}</strong> enrolled successfully at{' '}
                        <strong>{student.branchName}</strong>!
                    </Alert>

                    <Typography variant="h6" fontWeight={700} gutterBottom>
                        Enrollment Breakdown — {student.programName}
                    </Typography>
                    <Typography variant="body2" color="text.secondary" gutterBottom>
                        Mobile: {student.mobile} | Discount: {student.discountPercent}%
                    </Typography>

                    <Table size="small" sx={{ my: 2 }}>
                        <TableHead>
                            <TableRow>
                                <TableCell>Course Name</TableCell>
                                <TableCell align="right">Fee</TableCell>
                                <TableCell align="right">Discount</TableCell>
                                <TableCell align="right">Payable</TableCell>
                            </TableRow>
                        </TableHead>
                        <TableBody>
                            {student.courses.map((c) => (
                                <TableRow key={c.courseId}>
                                    <TableCell>{c.courseName}</TableCell>
                                    <TableCell align="right">{formatBdt(c.fee)}</TableCell>
                                    <TableCell align="right">{formatBdt(c.discount)}</TableCell>
                                    <TableCell align="right" sx={{ fontWeight: 600 }}>
                                        {formatBdt(c.payable)}
                                    </TableCell>
                                </TableRow>
                            ))}
                            <TableRow>
                                <TableCell sx={{ fontWeight: 700 }}>Total</TableCell>
                                <TableCell align="right" sx={{ fontWeight: 700 }}>
                                    {formatBdt(student.totalFee)}
                                </TableCell>
                                <TableCell align="right" sx={{ fontWeight: 700 }}>
                                    {formatBdt(student.totalDiscount)}
                                </TableCell>
                                <TableCell align="right" sx={{ fontWeight: 700, color: 'primary.main' }}>
                                    {formatBdt(student.totalPayable)}
                                </TableCell>
                            </TableRow>
                        </TableBody>
                    </Table>

                    <Stack direction="row" spacing={2} mt={3}>
                        <Button variant="contained" component={RouterLink} to={`/students/${student.id}`}>
                            View Student Details
                        </Button>
                        <Button variant="outlined" onClick={handleEnrollAnother}>
                            Enroll Another Student
                        </Button>
                    </Stack>
                </CardContent>
            </Card>
        );
    }

    return (
        <Grid container spacing={3}>
            <Grid item xs={12} md={7}>
                <Card>
                    <CardContent>
                        <Typography variant="h5" fontWeight={700} gutterBottom>
                            Student Enrollment
                        </Typography>
                        <Alert severity={activeBranch ? 'info' : 'warning'} sx={{ mb: 2 }}>
                            {activeBranch
                                ? `Enrolling at Active Counter: ${activeBranch.code} - ${activeBranch.name}`
                                : 'No active branch selected. Please select or create a branch first.'}
                        </Alert>

                        <Box component="form" onSubmit={handleSubmit}>
                            <Stack spacing={2.5}>
                                <TextField
                                    label="Student Name"
                                    required
                                    size="small"
                                    value={name}
                                    onChange={(e) => setName(e.target.value)}
                                />
                                <TextField
                                    label="Mobile Number"
                                    required
                                    size="small"
                                    value={mobile}
                                    onChange={(e) => setMobile(e.target.value)}
                                    placeholder="e.g., 01711223344"
                                />

                                <FormControl size="small" required>
                                    <InputLabel id="program-select-label">Program</InputLabel>
                                    <Select
                                        labelId="program-select-label"
                                        label="Program"
                                        value={programId}
                                        onChange={(e) => handleProgramChange(e.target.value)}
                                    >
                                        {programList.data.map((p) => (
                                            <MenuItem key={p.id} value={String(p.id)}>
                                                {p.name}
                                            </MenuItem>
                                        ))}
                                    </Select>
                                </FormControl>

                                {selectedProgram && (
                                    <Box>
                                        <Typography variant="subtitle2" gutterBottom>
                                            Select Courses (at least 1 required)
                                        </Typography>
                                        <FormGroup>
                                            {selectedProgram.courses.map((course) => (
                                                <FormControlLabel
                                                    key={course.id}
                                                    control={
                                                        <Checkbox
                                                            checked={selectedCourseIds.includes(course.id)}
                                                            onChange={() => handleToggleCourse(course.id)}
                                                        />
                                                    }
                                                    label={`${course.name} — ${formatBdt(course.fee)}`}
                                                />
                                            ))}
                                        </FormGroup>
                                    </Box>
                                )}

                                <TextField
                                    label="Discount (%)"
                                    type="number"
                                    size="small"
                                    value={discountPercent}
                                    onChange={(e) => setDiscountPercent(e.target.value)}
                                    inputProps={{ min: 0, max: 100, step: 0.01 }}
                                />

                                {(formError || enrollState.isError) && (
                                    <Alert severity="error">{formError || enrollState.errorMessage}</Alert>
                                )}

                                <Button
                                    type="submit"
                                    variant="contained"
                                    size="large"
                                    disabled={enrollState.isLoading || !activeBranch}
                                >
                                    {enrollState.isLoading ? 'Saving Enrollment...' : 'Save Enrollment'}
                                </Button>
                            </Stack>
                        </Box>
                    </CardContent>
                </Card>
            </Grid>

            <Grid item xs={12} md={5}>
                <Card>
                    <CardContent>
                        <Typography variant="h6" fontWeight={600} gutterBottom>
                            Live Fee Preview
                        </Typography>
                        <Divider sx={{ mb: 2 }} />
                        {!preview || preview.courses.length === 0 ? (
                            <Typography variant="body2" color="text.secondary">
                                Select a program and courses to preview fee, discount, and payable amounts.
                            </Typography>
                        ) : (
                            <Stack spacing={1.5}>
                                <Table size="small">
                                    <TableHead>
                                        <TableRow>
                                            <TableCell>Course</TableCell>
                                            <TableCell align="right">Fee</TableCell>
                                            <TableCell align="right">Discount</TableCell>
                                            <TableCell align="right">Payable</TableCell>
                                        </TableRow>
                                    </TableHead>
                                    <TableBody>
                                        {preview.courses.map((c) => (
                                            <TableRow key={c.courseId}>
                                                <TableCell>{c.courseName}</TableCell>
                                                <TableCell align="right">{c.fee}</TableCell>
                                                <TableCell align="right">{c.discount}</TableCell>
                                                <TableCell align="right">{c.payable}</TableCell>
                                            </TableRow>
                                        ))}
                                    </TableBody>
                                </Table>
                                <Divider />
                                <Stack direction="row" justifyContent="space-between">
                                    <Typography variant="body2">Total Fee</Typography>
                                    <Typography fontWeight={600}>{formatBdt(preview.totalFee)}</Typography>
                                </Stack>
                                <Stack direction="row" justifyContent="space-between">
                                    <Typography variant="body2">Total Discount</Typography>
                                    <Typography fontWeight={600}>{formatBdt(preview.totalDiscount)}</Typography>
                                </Stack>
                                <Stack direction="row" justifyContent="space-between">
                                    <Typography variant="subtitle1" fontWeight={700}>
                                        Total Payable
                                    </Typography>
                                    <Typography variant="subtitle1" fontWeight={700} color="primary">
                                        {formatBdt(preview.totalPayable)}
                                    </Typography>
                                </Stack>
                            </Stack>
                        )}
                    </CardContent>
                </Card>
            </Grid>
        </Grid>
    );
};

export default EnrollPage;
