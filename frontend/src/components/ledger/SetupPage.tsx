import React, { useEffect, useState } from 'react';
import { useDispatch, useSelector } from 'react-redux';
import {
    Accordion,
    AccordionDetails,
    AccordionSummary,
    Alert,
    Box,
    Button,
    Card,
    CardContent,
    Chip,
    Divider,
    Grid,
    IconButton,
    Stack,
    Table,
    TableBody,
    TableCell,
    TableHead,
    TableRow,
    TextField,
    Typography,
} from '@mui/material';
import AddIcon from '@mui/icons-material/Add';
import DeleteOutlineIcon from '@mui/icons-material/DeleteOutline';
import EditIcon from '@mui/icons-material/Edit';
import ExpandMoreIcon from '@mui/icons-material/ExpandMore';
import SaveIcon from '@mui/icons-material/Save';
import CloseIcon from '@mui/icons-material/Close';
import { formatBdt, formatDhakaDateTime } from '@/helpers/utils/dhakaTime';
import { selectBranchesState } from '@/state/features/branches/branchesSelector';
import { createBranch, resetCreateBranch } from '@/state/features/branches/branchesSlice';
import { selectProgramsState } from '@/state/features/programs/programsSelector';
import {
    createProgram,
    getPrograms,
    resetCreateProgram,
    resetUpdateCourseFee,
    updateCourseFee,
} from '@/state/features/programs/programsSlice';
import { AppDispatch } from '@/state/store';

interface CourseDraftRow {
    name: string;
    fee: string;
}

const SetupPage: React.FC = () => {
    const dispatch = useDispatch<AppDispatch>();
    const { branchList, createBranch: createBranchState } = useSelector(selectBranchesState);
    const { programList, createProgram: createProgramState, updateCourseFee: updateFeeState } =
        useSelector(selectProgramsState);

    // Branch form
    const [branchName, setBranchName] = useState('');
    const [branchCode, setBranchCode] = useState('');
    const [branchFormError, setBranchFormError] = useState('');

    // Program form
    const [programName, setProgramName] = useState('');
    const [courseRows, setCourseRows] = useState<CourseDraftRow[]>([{ name: '', fee: '' }]);
    const [programFormError, setProgramFormError] = useState('');

    // Inline fee edit
    const [editingCourseId, setEditingCourseId] = useState<number | null>(null);
    const [editingFeeValue, setEditingFeeValue] = useState('');
    const [feeEditError, setFeeEditError] = useState('');

    useEffect(() => {
        dispatch(getPrograms());
        return () => {
            dispatch(resetCreateBranch());
            dispatch(resetCreateProgram());
            dispatch(resetUpdateCourseFee());
        };
    }, [dispatch]);

    useEffect(() => {
        if (createBranchState.isSuccess) {
            setBranchName('');
            setBranchCode('');
            setBranchFormError('');
        }
    }, [createBranchState.isSuccess]);

    useEffect(() => {
        if (createProgramState.isSuccess) {
            setProgramName('');
            setCourseRows([{ name: '', fee: '' }]);
            setProgramFormError('');
        }
    }, [createProgramState.isSuccess]);

    useEffect(() => {
        if (updateFeeState.isSuccess) {
            setEditingCourseId(null);
            setEditingFeeValue('');
            setFeeEditError('');
        }
    }, [updateFeeState.isSuccess]);

    const handleCreateBranch = (e: React.FormEvent) => {
        e.preventDefault();
        setBranchFormError('');

        const trimmedName = branchName.trim();
        const trimmedCode = branchCode.trim();

        if (!trimmedName) {
            setBranchFormError('Branch Name is required.');
            return;
        }
        if (trimmedCode && !/^[0-9]{3}$/.test(trimmedCode)) {
            setBranchFormError('Branch Code must be exactly 3 digits (e.g., 001), or leave blank for auto-assign.');
            return;
        }

        dispatch(
            createBranch({
                name: trimmedName,
                code: trimmedCode || undefined,
            })
        );
    };

    const handleAddCourseRow = () => {
        setCourseRows((prev) => [...prev, { name: '', fee: '' }]);
    };

    const handleRemoveCourseRow = (idx: number) => {
        setCourseRows((prev) => (prev.length > 1 ? prev.filter((_, i) => i !== idx) : prev));
    };

    const handleCourseRowChange = (idx: number, field: keyof CourseDraftRow, value: string) => {
        setCourseRows((prev) => prev.map((row, i) => (i === idx ? { ...row, [field]: value } : row)));
    };

    const handleCreateProgram = (e: React.FormEvent) => {
        e.preventDefault();
        setProgramFormError('');

        const trimmedProgram = programName.trim();
        if (!trimmedProgram) {
            setProgramFormError('Program Name is required.');
            return;
        }

        const parsedCourses: { name: string; fee: number }[] = [];
        for (let i = 0; i < courseRows.length; i++) {
            const cName = courseRows[i].name.trim();
            const feeNum = Number(courseRows[i].fee);
            if (!cName) {
                setProgramFormError(`Course #${i + 1} name is required.`);
                return;
            }
            if (!Number.isInteger(feeNum) || feeNum < 0 || courseRows[i].fee.trim() === '') {
                setProgramFormError(`Course "${cName}" fee must be a non-negative whole integer (BDT).`);
                return;
            }
            parsedCourses.push({ name: cName, fee: feeNum });
        }

        dispatch(createProgram({ name: trimmedProgram, courses: parsedCourses }));
    };

    const startEditFee = (courseId: number, currentFee: number) => {
        setEditingCourseId(courseId);
        setEditingFeeValue(String(currentFee));
        setFeeEditError('');
        dispatch(resetUpdateCourseFee());
    };

    const handleSaveFee = (courseId: number) => {
        const feeNum = Number(editingFeeValue);
        if (!Number.isInteger(feeNum) || feeNum < 0 || editingFeeValue.trim() === '') {
            setFeeEditError('Fee must be a non-negative integer (BDT).');
            return;
        }
        setFeeEditError('');
        dispatch(updateCourseFee({ courseId, fee: feeNum }));
    };

    return (
        <Stack spacing={3}>
            <Box>
                <Typography variant="h5" fontWeight={700}>
                    Setup (Admin)
                </Typography>
                <Typography variant="body2" color="text.secondary">
                    Configure branches, academic programs, and course fees.
                </Typography>
            </Box>

            <Grid container spacing={3}>
                {/* Section 1: Branches */}
                <Grid item xs={12} md={5}>
                    <Card>
                        <CardContent>
                            <Typography variant="h6" fontWeight={600} gutterBottom>
                                Branches
                            </Typography>

                            <Box component="form" onSubmit={handleCreateBranch} sx={{ mb: 3 }}>
                                <Stack spacing={2}>
                                    <TextField
                                        label="Branch Name"
                                        required
                                        size="small"
                                        value={branchName}
                                        onChange={(e) => setBranchName(e.target.value)}
                                        placeholder="e.g., Dhaka Main"
                                    />
                                    <TextField
                                        label="Branch Code (Optional 3-digit)"
                                        size="small"
                                        value={branchCode}
                                        onChange={(e) => setBranchCode(e.target.value)}
                                        placeholder="e.g., 001 (auto-assigned if blank)"
                                        inputProps={{ maxLength: 3 }}
                                    />
                                    {(branchFormError || createBranchState.isError) && (
                                        <Alert severity="error">
                                            {branchFormError || createBranchState.errorMessage}
                                        </Alert>
                                    )}
                                    <Button
                                        type="submit"
                                        variant="contained"
                                        disabled={createBranchState.isLoading}
                                    >
                                        {createBranchState.isLoading ? 'Creating...' : 'Create Branch'}
                                    </Button>
                                </Stack>
                            </Box>

                            <Divider sx={{ mb: 2 }} />
                            <Typography variant="subtitle2" gutterBottom>
                                Existing Branches ({branchList.data.length})
                            </Typography>
                            <Table size="small">
                                <TableHead>
                                    <TableRow>
                                        <TableCell>Code</TableCell>
                                        <TableCell>Name</TableCell>
                                        <TableCell>Created (BDT)</TableCell>
                                    </TableRow>
                                </TableHead>
                                <TableBody>
                                    {branchList.data.length === 0 ? (
                                        <TableRow>
                                            <TableCell colSpan={3} align="center">
                                                No branches found
                                            </TableCell>
                                        </TableRow>
                                    ) : (
                                        branchList.data.map((b) => (
                                            <TableRow key={b.id}>
                                                <TableCell>
                                                    <Chip label={b.code} size="small" variant="outlined" />
                                                </TableCell>
                                                <TableCell>{b.name}</TableCell>
                                                <TableCell>{formatDhakaDateTime(b.createdAt)}</TableCell>
                                            </TableRow>
                                        ))
                                    )}
                                </TableBody>
                            </Table>
                        </CardContent>
                    </Card>
                </Grid>

                {/* Section 2: Create Program & Courses */}
                <Grid item xs={12} md={7}>
                    <Card>
                        <CardContent>
                            <Typography variant="h6" fontWeight={600} gutterBottom>
                                Programs & Courses
                            </Typography>

                            <Box component="form" onSubmit={handleCreateProgram}>
                                <Stack spacing={2}>
                                    <TextField
                                        label="Program Name"
                                        required
                                        size="small"
                                        value={programName}
                                        onChange={(e) => setProgramName(e.target.value)}
                                        placeholder="e.g., Web Development - Spring 2027 Batch"
                                    />

                                    <Stack direction="row" justifyContent="space-between" alignItems="center">
                                        <Typography variant="subtitle2">Courses</Typography>
                                        <Button
                                            type="button"
                                            size="small"
                                            startIcon={<AddIcon />}
                                            onClick={handleAddCourseRow}
                                        >
                                            Add Course
                                        </Button>
                                    </Stack>

                                    {courseRows.map((row, idx) => (
                                        <Stack key={idx} direction="row" spacing={1.5} alignItems="center">
                                            <TextField
                                                label={`Course #${idx + 1} Name`}
                                                size="small"
                                                required
                                                fullWidth
                                                value={row.name}
                                                onChange={(e) => handleCourseRowChange(idx, 'name', e.target.value)}
                                            />
                                            <TextField
                                                label="Fee (BDT)"
                                                size="small"
                                                type="number"
                                                required
                                                sx={{ width: 160 }}
                                                inputProps={{ min: 0, step: 1 }}
                                                value={row.fee}
                                                onChange={(e) => handleCourseRowChange(idx, 'fee', e.target.value)}
                                            />
                                            <IconButton
                                                aria-label="Remove course row"
                                                onClick={() => handleRemoveCourseRow(idx)}
                                                disabled={courseRows.length === 1}
                                                color="error"
                                                size="small"
                                            >
                                                <DeleteOutlineIcon />
                                            </IconButton>
                                        </Stack>
                                    ))}

                                    {(programFormError || createProgramState.isError) && (
                                        <Alert severity="error">
                                            {programFormError || createProgramState.errorMessage}
                                        </Alert>
                                    )}

                                    <Button
                                        type="submit"
                                        variant="contained"
                                        disabled={createProgramState.isLoading}
                                    >
                                        {createProgramState.isLoading ? 'Creating Program...' : 'Create Program'}
                                    </Button>
                                </Stack>
                            </Box>
                        </CardContent>
                    </Card>
                </Grid>

                {/* Section 3: Existing Programs & Fee Management */}
                <Grid item xs={12}>
                    <Card>
                        <CardContent>
                            <Stack direction="row" justifyContent="space-between" alignItems="center" mb={1} flexWrap="wrap" gap={1}>
                                <Typography variant="h6" fontWeight={600}>
                                    Existing Programs & Fee Management
                                </Typography>
                                <Alert severity="info" sx={{ py: 0 }}>
                                    Changing a course fee only affects future enrollments.
                                </Alert>
                            </Stack>

                            {(feeEditError || updateFeeState.isError) && (
                                <Alert severity="error" sx={{ mb: 2 }}>
                                    {feeEditError || updateFeeState.errorMessage}
                                </Alert>
                            )}

                            {programList.data.length === 0 ? (
                                <Typography variant="body2" color="text.secondary" sx={{ py: 2 }}>
                                    No programs created yet.
                                </Typography>
                            ) : (
                                programList.data.map((program) => (
                                    <Accordion key={program.id} defaultExpanded>
                                        <AccordionSummary expandIcon={<ExpandMoreIcon />}>
                                            <Stack direction="row" spacing={2} alignItems="center">
                                                <Typography fontWeight={600}>{program.name}</Typography>
                                                <Chip label={`${program.courses.length} courses`} size="small" />
                                            </Stack>
                                        </AccordionSummary>
                                        <AccordionDetails>
                                            <Table size="small">
                                                <TableHead>
                                                    <TableRow>
                                                        <TableCell>Course Name</TableCell>
                                                        <TableCell>Current Fee</TableCell>
                                                        <TableCell>Updated (BDT)</TableCell>
                                                        <TableCell align="right">Action</TableCell>
                                                    </TableRow>
                                                </TableHead>
                                                <TableBody>
                                                    {program.courses.map((course) => {
                                                        const isEditing = editingCourseId === course.id;
                                                        return (
                                                            <TableRow key={course.id}>
                                                                <TableCell>{course.name}</TableCell>
                                                                <TableCell>
                                                                    {isEditing ? (
                                                                        <TextField
                                                                            size="small"
                                                                            type="number"
                                                                            value={editingFeeValue}
                                                                            onChange={(e) => setEditingFeeValue(e.target.value)}
                                                                            inputProps={{ min: 0, step: 1 }}
                                                                            sx={{ width: 140 }}
                                                                        />
                                                                    ) : (
                                                                        formatBdt(course.fee)
                                                                    )}
                                                                </TableCell>
                                                                <TableCell>{formatDhakaDateTime(course.updatedAt)}</TableCell>
                                                                <TableCell align="right">
                                                                    {isEditing ? (
                                                                        <Stack direction="row" spacing={1} justifyContent="flex-end">
                                                                            <Button
                                                                                size="small"
                                                                                variant="contained"
                                                                                startIcon={<SaveIcon />}
                                                                                disabled={updateFeeState.isLoading}
                                                                                onClick={() => handleSaveFee(course.id)}
                                                                            >
                                                                                Save
                                                                            </Button>
                                                                            <Button
                                                                                size="small"
                                                                                startIcon={<CloseIcon />}
                                                                                onClick={() => setEditingCourseId(null)}
                                                                            >
                                                                                Cancel
                                                                            </Button>
                                                                        </Stack>
                                                                    ) : (
                                                                        <Button
                                                                            size="small"
                                                                            startIcon={<EditIcon />}
                                                                            onClick={() => startEditFee(course.id, course.fee)}
                                                                        >
                                                                            Edit Fee
                                                                        </Button>
                                                                    )}
                                                                </TableCell>
                                                            </TableRow>
                                                        );
                                                    })}
                                                </TableBody>
                                            </Table>
                                        </AccordionDetails>
                                    </Accordion>
                                ))
                            )}
                        </CardContent>
                    </Card>
                </Grid>
            </Grid>
        </Stack>
    );
};

export default SetupPage;
