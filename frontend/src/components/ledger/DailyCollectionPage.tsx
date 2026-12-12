import React, { useEffect, useState } from 'react';
import { useDispatch, useSelector } from 'react-redux';
import { Link as RouterLink } from 'react-router-dom';
import {
    Alert,
    Box,
    Card,
    CardContent,
    Chip,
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
    TextField,
    Typography,
} from '@mui/material';
import { formatBdt, formatDhakaDateTime, getTodayDhakaDateInput } from '@/helpers/utils/dhakaTime';
import { selectActiveBranchId, selectBranchesState } from '@/state/features/branches/branchesSelector';
import { selectReportsState } from '@/state/features/reports/reportsSelector';
import { getDailyCollection } from '@/state/features/reports/reportsSlice';
import { AppDispatch } from '@/state/store';

const DailyCollectionPage: React.FC = () => {
    const dispatch = useDispatch<AppDispatch>();
    const { branchList } = useSelector(selectBranchesState);
    const activeBranchId = useSelector(selectActiveBranchId);
    const { dailyCollection } = useSelector(selectReportsState);

    const [selectedBranchId, setSelectedBranchId] = useState<string>('');
    const [date, setDate] = useState<string>(() => getTodayDhakaDateInput());

    useEffect(() => {
        if (!selectedBranchId && activeBranchId) {
            setSelectedBranchId(String(activeBranchId));
        }
    }, [activeBranchId, selectedBranchId]);

    useEffect(() => {
        const branchIdNum = Number(selectedBranchId);
        if (Number.isInteger(branchIdNum) && branchIdNum > 0 && date) {
            dispatch(getDailyCollection({ branchId: branchIdNum, date }));
        }
    }, [dispatch, selectedBranchId, date]);

    const report = dailyCollection.data;

    return (
        <Stack spacing={3}>
            <Box>
                <Typography variant="h5" fontWeight={700}>
                    Daily Collection Report
                </Typography>
                <Typography variant="body2" color="text.secondary">
                    Reconcile daily cash collections and reversals in Bangladesh Standard Time (Asia/Dhaka, UTC+6).
                </Typography>
            </Box>

            <Card>
                <CardContent>
                    <Stack direction="row" spacing={2} flexWrap="wrap">
                        <FormControl size="small" sx={{ minWidth: 240 }}>
                            <InputLabel id="collection-branch-label">Branch</InputLabel>
                            <Select
                                labelId="collection-branch-label"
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

                        <TextField
                            label="Date (Asia/Dhaka)"
                            type="date"
                            size="small"
                            value={date}
                            onChange={(e) => setDate(e.target.value)}
                            InputLabelProps={{ shrink: true }}
                        />
                    </Stack>
                </CardContent>
            </Card>

            {dailyCollection.isLoading && <LinearProgress />}

            {dailyCollection.isError && <Alert severity="error">{dailyCollection.errorMessage}</Alert>}

            {report && (
                <>
                    <Grid container spacing={2}>
                        <Grid item xs={12} sm={4}>
                            <Card>
                                <CardContent>
                                    <Typography variant="caption" color="text.secondary">
                                        Total Collected
                                    </Typography>
                                    <Typography variant="h5" fontWeight={700} color="success.main">
                                        {formatBdt(report.totalCollected)}
                                    </Typography>
                                </CardContent>
                            </Card>
                        </Grid>
                        <Grid item xs={12} sm={4}>
                            <Card>
                                <CardContent>
                                    <Typography variant="caption" color="text.secondary">
                                        Total Reversed
                                    </Typography>
                                    <Typography variant="h5" fontWeight={700} color="error.main">
                                        {formatBdt(report.totalReversed)}
                                    </Typography>
                                </CardContent>
                            </Card>
                        </Grid>
                        <Grid item xs={12} sm={4}>
                            <Card>
                                <CardContent>
                                    <Typography variant="caption" color="text.secondary">
                                        Net Collection
                                    </Typography>
                                    <Typography
                                        variant="h5"
                                        fontWeight={700}
                                        color={report.netCollection < 0 ? 'error.main' : 'primary.main'}
                                    >
                                        {formatBdt(report.netCollection)}
                                    </Typography>
                                </CardContent>
                            </Card>
                        </Grid>
                    </Grid>

                    <Card>
                        <CardContent>
                            <Typography variant="h6" fontWeight={600} gutterBottom>
                                Payments Collected ({report.payments.length})
                            </Typography>
                            <Table size="small">
                                <TableHead>
                                    <TableRow>
                                        <TableCell>Receipt #</TableCell>
                                        <TableCell>Student</TableCell>
                                        <TableCell align="right">Amount</TableCell>
                                        <TableCell>Received At (BDT)</TableCell>
                                        <TableCell>Status</TableCell>
                                    </TableRow>
                                </TableHead>
                                <TableBody>
                                    {report.payments.length === 0 ? (
                                        <TableRow>
                                            <TableCell colSpan={5} align="center">
                                                No payments collected on {report.date}.
                                            </TableCell>
                                        </TableRow>
                                    ) : (
                                        report.payments.map((p) => (
                                            <TableRow key={p.paymentId}>
                                                <TableCell sx={{ fontFamily: 'monospace', fontWeight: 700 }}>
                                                    {p.receiptNumber}
                                                </TableCell>
                                                <TableCell>
                                                    <Typography
                                                        component={RouterLink}
                                                        to={`/students/${p.studentId}`}
                                                        color="primary"
                                                        sx={{ textDecoration: 'none' }}
                                                    >
                                                        {p.studentName}
                                                    </Typography>
                                                </TableCell>
                                                <TableCell align="right">{formatBdt(p.amount)}</TableCell>
                                                <TableCell>{formatDhakaDateTime(p.receivedAt)}</TableCell>
                                                <TableCell>
                                                    <Chip
                                                        label={p.isReversed ? 'Reversed Later' : 'Active'}
                                                        color={p.isReversed ? 'warning' : 'success'}
                                                        size="small"
                                                        variant="outlined"
                                                    />
                                                </TableCell>
                                            </TableRow>
                                        ))
                                    )}
                                </TableBody>
                            </Table>
                        </CardContent>
                    </Card>

                    <Card>
                        <CardContent>
                            <Typography variant="h6" fontWeight={600} gutterBottom>
                                Reversals Processed ({report.reversals.length})
                            </Typography>
                            <Table size="small">
                                <TableHead>
                                    <TableRow>
                                        <TableCell>Original Receipt #</TableCell>
                                        <TableCell>Student</TableCell>
                                        <TableCell align="right">Amount</TableCell>
                                        <TableCell>Reason</TableCell>
                                        <TableCell>Reversed At (BDT)</TableCell>
                                    </TableRow>
                                </TableHead>
                                <TableBody>
                                    {report.reversals.length === 0 ? (
                                        <TableRow>
                                            <TableCell colSpan={5} align="center">
                                                No reversals processed on {report.date}.
                                            </TableCell>
                                        </TableRow>
                                    ) : (
                                        report.reversals.map((r) => (
                                            <TableRow key={r.reversalId}>
                                                <TableCell sx={{ fontFamily: 'monospace', fontWeight: 700 }}>
                                                    {r.originalReceiptNumber}
                                                </TableCell>
                                                <TableCell>
                                                    <Typography
                                                        component={RouterLink}
                                                        to={`/students/${r.studentId}`}
                                                        color="primary"
                                                        sx={{ textDecoration: 'none' }}
                                                    >
                                                        {r.studentName}
                                                    </Typography>
                                                </TableCell>
                                                <TableCell align="right">{formatBdt(r.amount)}</TableCell>
                                                <TableCell>{r.reason}</TableCell>
                                                <TableCell>{formatDhakaDateTime(r.reversedAt)}</TableCell>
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

export default DailyCollectionPage;
