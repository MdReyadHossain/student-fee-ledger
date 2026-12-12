import React, { useEffect, useState } from 'react';
import { useDispatch, useSelector } from 'react-redux';
import {
    Alert,
    Box,
    Card,
    CardContent,
    FormControl,
    Grid,
    InputLabel,
    LinearProgress,
    MenuItem,
    Select,
    Stack,
    Table,
    TableBody,
    TableCell,
    TableHead,
    TableRow,
    Typography,
} from '@mui/material';
import { formatBdt } from '@/helpers/utils/dhakaTime';
import { selectActiveBranchId, selectBranchesState } from '@/state/features/branches/branchesSelector';
import { selectReportsState } from '@/state/features/reports/reportsSelector';
import { getBranchDueReport } from '@/state/features/reports/reportsSlice';
import { AppDispatch } from '@/state/store';

const BranchDueReportPage: React.FC = () => {
    const dispatch = useDispatch<AppDispatch>();
    const { branchList } = useSelector(selectBranchesState);
    const activeBranchId = useSelector(selectActiveBranchId);
    const { branchDueReport } = useSelector(selectReportsState);

    const [selectedBranchId, setSelectedBranchId] = useState<string>('');

    useEffect(() => {
        if (!selectedBranchId && activeBranchId) {
            setSelectedBranchId(String(activeBranchId));
        }
    }, [activeBranchId, selectedBranchId]);

    useEffect(() => {
        const branchIdNum = Number(selectedBranchId);
        if (Number.isInteger(branchIdNum) && branchIdNum > 0) {
            dispatch(getBranchDueReport(branchIdNum));
        }
    }, [dispatch, selectedBranchId]);

    const report = branchDueReport.data;

    return (
        <Stack spacing={3}>
            <Box>
                <Typography variant="h5" fontWeight={700}>
                    Branch Due Report
                </Typography>
                <Typography variant="body2" color="text.secondary">
                    Program-wise total due for all students enrolled in the selected branch.
                </Typography>
            </Box>

            <Card>
                <CardContent>
                    <FormControl size="small" sx={{ minWidth: 260 }}>
                        <InputLabel id="due-report-branch-label">Branch</InputLabel>
                        <Select
                            labelId="due-report-branch-label"
                            label="Branch"
                            value={selectedBranchId}
                            onChange={(e) => setSelectedBranchId(e.target.value)}
                        >
                            {branchList.data.map((b) => (
                                <MenuItem key={b.id} value={String(b.id)}>
                                    {b.code} - {b.name}
                                </MenuItem>
                            ))}
                        </Select>
                    </FormControl>
                </CardContent>
            </Card>

            {branchDueReport.isLoading && <LinearProgress />}

            {branchDueReport.isError && <Alert severity="error">{branchDueReport.errorMessage}</Alert>}

            {report && (
                <>
                    <Grid container spacing={2}>
                        <Grid item xs={12} sm={3}>
                            <Card>
                                <CardContent>
                                    <Typography variant="caption" color="text.secondary">
                                        Grand Total Due
                                    </Typography>
                                    <Typography variant="h5" fontWeight={700} color="error.main">
                                        {formatBdt(report.grandTotalDue)}
                                    </Typography>
                                </CardContent>
                            </Card>
                        </Grid>
                        <Grid item xs={12} sm={3}>
                            <Card>
                                <CardContent>
                                    <Typography variant="caption" color="text.secondary">
                                        Total Payable
                                    </Typography>
                                    <Typography variant="h5" fontWeight={700}>
                                        {formatBdt(report.grandTotalPayable)}
                                    </Typography>
                                </CardContent>
                            </Card>
                        </Grid>
                        <Grid item xs={12} sm={3}>
                            <Card>
                                <CardContent>
                                    <Typography variant="caption" color="text.secondary">
                                        Total Paid
                                    </Typography>
                                    <Typography variant="h5" fontWeight={700} color="success.main">
                                        {formatBdt(report.grandTotalPaid)}
                                    </Typography>
                                </CardContent>
                            </Card>
                        </Grid>
                        <Grid item xs={12} sm={3}>
                            <Card>
                                <CardContent>
                                    <Typography variant="caption" color="text.secondary">
                                        Students (With Due / Total)
                                    </Typography>
                                    <Typography variant="h5" fontWeight={700}>
                                        {report.studentsWithDue} / {report.totalStudents}
                                    </Typography>
                                </CardContent>
                            </Card>
                        </Grid>
                    </Grid>

                    <Card>
                        <CardContent>
                            <Typography variant="h6" fontWeight={600} gutterBottom>
                                Program-wise Due Breakdown — {report.branchName}
                            </Typography>
                            <Table size="small">
                                <TableHead>
                                    <TableRow>
                                        <TableCell>Program Name</TableCell>
                                        <TableCell align="right">Total Students</TableCell>
                                        <TableCell align="right">Students with Due</TableCell>
                                        <TableCell align="right">Total Payable</TableCell>
                                        <TableCell align="right">Total Paid</TableCell>
                                        <TableCell align="right">Total Due</TableCell>
                                    </TableRow>
                                </TableHead>
                                <TableBody>
                                    {report.programs.length === 0 ? (
                                        <TableRow>
                                            <TableCell colSpan={6} align="center">
                                                No students enrolled in this branch.
                                            </TableCell>
                                        </TableRow>
                                    ) : (
                                        report.programs.map((p) => (
                                            <TableRow key={p.programId}>
                                                <TableCell sx={{ fontWeight: 600 }}>{p.programName}</TableCell>
                                                <TableCell align="right">{p.totalStudents}</TableCell>
                                                <TableCell align="right">{p.studentsWithDue}</TableCell>
                                                <TableCell align="right">{formatBdt(p.totalPayable)}</TableCell>
                                                <TableCell align="right">{formatBdt(p.totalPaid)}</TableCell>
                                                <TableCell align="right" sx={{ fontWeight: 700, color: p.totalDue > 0 ? 'error.main' : 'success.main' }}>
                                                    {formatBdt(p.totalDue)}
                                                </TableCell>
                                            </TableRow>
                                        ))
                                    )}
                                </TableBody>
                            </Table>
                        </CardContent>
                    </Card>
                </>
            )}
        </Stack>
    );
};

export default BranchDueReportPage;
