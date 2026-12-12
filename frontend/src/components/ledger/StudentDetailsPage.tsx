import React, { useEffect, useRef, useState } from 'react';
import { useDispatch, useSelector } from 'react-redux';
import { Link as RouterLink, useParams } from 'react-router-dom';
import {
    Alert,
    Box,
    Button,
    Card,
    CardContent,
    Chip,
    Dialog,
    DialogActions,
    DialogContent,
    DialogTitle,
    Grid,
    LinearProgress,
    Stack,
    Table,
    TableBody,
    TableCell,
    TableHead,
    TableRow,
    TextField,
    Typography,
} from '@mui/material';
import ArrowBackIcon from '@mui/icons-material/ArrowBack';
import {
    dhakaLocalInputToIsoWithOffset,
    formatBdt,
    formatDhakaDateTime,
} from '@/helpers/utils/dhakaTime';
import { generateIdempotencyKey } from '@/helpers/utils/idempotency';
import { selectActiveBranch } from '@/state/features/branches/branchesSelector';
import { selectPaymentsState } from '@/state/features/payments/paymentsSelector';
import {
    collectPayment,
    resetCollectPayment,
    resetReversePayment,
    reversePayment,
} from '@/state/features/payments/paymentsSlice';
import { selectStudentsState } from '@/state/features/students/studentsSelector';
import { IStudentPayment } from '@/state/features/students/students.interface';
import { getStudentDetails, resetGetStudentDetails } from '@/state/features/students/studentsSlice';
import { AppDispatch } from '@/state/store';

const StudentDetailsPage: React.FC = () => {
    const { studentId } = useParams<{ studentId: string }>();
    const numericStudentId = Number(studentId);

    const dispatch = useDispatch<AppDispatch>();
    const activeBranch = useSelector(selectActiveBranch);
    const { studentDetails } = useSelector(selectStudentsState);
    const { collectPayment: collectState, reversePayment: reverseState } = useSelector(selectPaymentsState);

    // Collect Payment form state
    const [amount, setAmount] = useState('');
    const [receivedAtLocal, setReceivedAtLocal] = useState('');
    const [paymentFormError, setPaymentFormError] = useState('');
    const paymentIdempKeyRef = useRef<string>(generateIdempotencyKey());

    // Reversal modal state
    const [reversingPayment, setReversingPayment] = useState<IStudentPayment | null>(null);
    const [reversalReason, setReversalReason] = useState('');
    const [reversalError, setReversalError] = useState('');
    const reversalIdempKeyRef = useRef<string>(generateIdempotencyKey());

    useEffect(() => {
        if (Number.isInteger(numericStudentId) && numericStudentId > 0) {
            dispatch(getStudentDetails(numericStudentId));
        }
        return () => {
            dispatch(resetGetStudentDetails());
            dispatch(resetCollectPayment());
            dispatch(resetReversePayment());
        };
    }, [dispatch, numericStudentId]);

    useEffect(() => {
        if (collectState.isSuccess) {
            setAmount('');
            setReceivedAtLocal('');
            setPaymentFormError('');
            paymentIdempKeyRef.current = generateIdempotencyKey();
        }
    }, [collectState.isSuccess]);

    useEffect(() => {
        if (collectState.isError) {
            // Rotate key after a rejected attempt so a corrected retry can proceed
            paymentIdempKeyRef.current = generateIdempotencyKey();
        }
    }, [collectState.isError]);

    useEffect(() => {
        if (reverseState.isSuccess) {
            setReversingPayment(null);
            setReversalReason('');
            setReversalError('');
            reversalIdempKeyRef.current = generateIdempotencyKey();
        }
    }, [reverseState.isSuccess]);

    useEffect(() => {
        if (reverseState.isError) {
            reversalIdempKeyRef.current = generateIdempotencyKey();
        }
    }, [reverseState.isError]);

    const handleCollectPayment = (e: React.FormEvent) => {
        e.preventDefault();
        if (collectState.isLoading) return;

        setPaymentFormError('');
        if (!activeBranch) {
            setPaymentFormError('Please select an active branch from the top bar first.');
            return;
        }
        const parsedAmount = Number(amount);
        if (!Number.isInteger(parsedAmount) || parsedAmount <= 0 || amount.trim() === '') {
            setPaymentFormError('Payment amount must be a positive whole integer (BDT).');
            return;
        }

        dispatch(
            collectPayment({
                studentId: numericStudentId,
                branchId: activeBranch.id,
                amount: parsedAmount,
                receivedAt: dhakaLocalInputToIsoWithOffset(receivedAtLocal),
                idempotencyKey: paymentIdempKeyRef.current,
            })
        );
    };

    const openReverseModal = (payment: IStudentPayment) => {
        setReversingPayment(payment);
        setReversalReason('');
        setReversalError('');
        reversalIdempKeyRef.current = generateIdempotencyKey();
        dispatch(resetReversePayment());
    };

    const handleConfirmReverse = () => {
        if (!reversingPayment || reverseState.isLoading) return;
        const trimmed = reversalReason.trim();
        if (!trimmed) {
            setReversalError('Reversal reason is required.');
            return;
        }
        setReversalError('');
        dispatch(
            reversePayment({
                paymentId: reversingPayment.id,
                studentId: numericStudentId,
                reason: trimmed,
                idempotencyKey: reversalIdempKeyRef.current,
            })
        );
    };

    if (studentDetails.isLoading && !studentDetails.data) {
        return <LinearProgress />;
    }

    if (studentDetails.isError && !studentDetails.data) {
        return (
            <Stack spacing={2}>
                <Alert severity="error">{studentDetails.errorMessage}</Alert>
                <Button startIcon={<ArrowBackIcon />} component={RouterLink} to="/students">
                    Back to Students
                </Button>
            </Stack>
        );
    }

    const student = studentDetails.data;
    if (!student) return null;

    return (
        <Stack spacing={3}>
            <Box>
                <Button
                    startIcon={<ArrowBackIcon />}
                    component={RouterLink}
                    to="/students"
                    size="small"
                    sx={{ mb: 1 }}
                >
                    Back to Students
                </Button>
                <Stack direction="row" justifyContent="space-between" alignItems="center" flexWrap="wrap" gap={2}>
                    <Box>
                        <Typography variant="h5" fontWeight={700}>
                            {student.name}
                        </Typography>
                        <Typography variant="body2" color="text.secondary">
                            Mobile: {student.mobile} | Program: {student.programName} | Enrolled Branch:{' '}
                            {student.branchName} | Enrolled: {formatDhakaDateTime(student.enrolledAt)}
                        </Typography>
                    </Box>
                    {student.due === 0 && <Chip label="Fully Paid" color="success" />}
                </Stack>
            </Box>

            {/* Summary Cards */}
            <Grid container spacing={2}>
                <Grid item xs={12} sm={4}>
                    <Card>
                        <CardContent>
                            <Typography variant="caption" color="text.secondary">
                                Total Payable (Discount: {student.discountPercent}%)
                            </Typography>
                            <Typography variant="h5" fontWeight={700}>
                                {formatBdt(student.totalPayable)}
                            </Typography>
                        </CardContent>
                    </Card>
                </Grid>
                <Grid item xs={12} sm={4}>
                    <Card>
                        <CardContent>
                            <Typography variant="caption" color="text.secondary">
                                Total Paid (Active)
                            </Typography>
                            <Typography variant="h5" fontWeight={700} color="success.main">
                                {formatBdt(student.totalPaid)}
                            </Typography>
                        </CardContent>
                    </Card>
                </Grid>
                <Grid item xs={12} sm={4}>
                    <Card>
                        <CardContent>
                            <Typography variant="caption" color="text.secondary">
                                Current Due
                            </Typography>
                            <Typography
                                variant="h5"
                                fontWeight={700}
                                color={student.due > 0 ? 'error.main' : 'success.main'}
                            >
                                {formatBdt(student.due)}
                            </Typography>
                        </CardContent>
                    </Card>
                </Grid>
            </Grid>

            <Grid container spacing={3}>
                {/* Course Breakdown */}
                <Grid item xs={12} md={7}>
                    <Card>
                        <CardContent>
                            <Typography variant="h6" fontWeight={600} gutterBottom>
                                Course-wise Breakdown
                            </Typography>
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
                                </TableBody>
                            </Table>
                        </CardContent>
                    </Card>
                </Grid>

                {/* Collect Payment Form */}
                <Grid item xs={12} md={5}>
                    <Card>
                        <CardContent>
                            <Typography variant="h6" fontWeight={600} gutterBottom>
                                Collect Payment
                            </Typography>

                            {student.due === 0 ? (
                                <Alert severity="success">
                                    This student has <strong>Fully Paid</strong> all fees. No due remaining.
                                </Alert>
                            ) : (
                                <Box component="form" onSubmit={handleCollectPayment}>
                                    <Stack spacing={2}>
                                        <Alert severity={activeBranch ? 'info' : 'warning'} sx={{ py: 0.5 }}>
                                            {activeBranch
                                                ? `Receiving at: ${activeBranch.code} - ${activeBranch.name}`
                                                : 'Select an active branch in the top bar.'}
                                        </Alert>

                                        <TextField
                                            label="Amount (BDT)"
                                            type="number"
                                            size="small"
                                            required
                                            value={amount}
                                            onChange={(e) => setAmount(e.target.value)}
                                            inputProps={{ min: 1, max: student.due, step: 1 }}
                                            helperText={`Max remaining due: ${formatBdt(student.due)}`}
                                        />

                                        <TextField
                                            label="Received At (Bangladesh Time UTC+6, Optional)"
                                            type="datetime-local"
                                            size="small"
                                            value={receivedAtLocal}
                                            onChange={(e) => setReceivedAtLocal(e.target.value)}
                                            InputLabelProps={{ shrink: true }}
                                            helperText="Leave blank to record current time"
                                        />

                                        {(paymentFormError || collectState.isError) && (
                                            <Alert severity="error">
                                                {paymentFormError || collectState.errorMessage}
                                            </Alert>
                                        )}

                                        {collectState.isSuccess && collectState.data && (
                                            <Alert severity="success">
                                                Receipt Generated:{' '}
                                                <strong style={{ fontFamily: 'monospace' }}>
                                                    {collectState.data.receiptNumber}
                                                </strong>
                                            </Alert>
                                        )}

                                        <Button
                                            type="submit"
                                            variant="contained"
                                            color="primary"
                                            disabled={collectState.isLoading || !activeBranch}
                                        >
                                            {collectState.isLoading ? 'Processing...' : 'Collect Payment'}
                                        </Button>
                                    </Stack>
                                </Box>
                            )}
                        </CardContent>
                    </Card>
                </Grid>
            </Grid>

            {/* Payments & Reversals History */}
            <Card>
                <CardContent>
                    <Typography variant="h6" fontWeight={600} gutterBottom>
                        Payments & Reversals History
                    </Typography>
                    <Box sx={{ overflowX: 'auto' }}>
                        <Table size="small">
                            <TableHead>
                                <TableRow>
                                    <TableCell>Receipt #</TableCell>
                                    <TableCell align="right">Amount</TableCell>
                                    <TableCell>Branch</TableCell>
                                    <TableCell>Received At (BDT)</TableCell>
                                    <TableCell>Status</TableCell>
                                    <TableCell>Reversal Details</TableCell>
                                    <TableCell align="right">Action</TableCell>
                                </TableRow>
                            </TableHead>
                            <TableBody>
                                {student.payments.length === 0 ? (
                                    <TableRow>
                                        <TableCell colSpan={7} align="center" sx={{ py: 3 }}>
                                            No payments recorded yet.
                                        </TableCell>
                                    </TableRow>
                                ) : (
                                    student.payments.map((payment) => (
                                        <TableRow key={payment.id}>
                                            <TableCell sx={{ fontFamily: 'monospace', fontWeight: 700 }}>
                                                {payment.receiptNumber}
                                            </TableCell>
                                            <TableCell align="right">{formatBdt(payment.amount)}</TableCell>
                                            <TableCell>{payment.branchName}</TableCell>
                                            <TableCell>{formatDhakaDateTime(payment.receivedAt)}</TableCell>
                                            <TableCell>
                                                <Chip
                                                    label={payment.isReversed ? 'Reversed' : 'Active'}
                                                    color={payment.isReversed ? 'error' : 'success'}
                                                    size="small"
                                                    variant="outlined"
                                                />
                                            </TableCell>
                                            <TableCell>
                                                {payment.isReversed && payment.reversal ? (
                                                    <Box>
                                                        <Typography variant="caption" display="block">
                                                            <strong>Reason:</strong> {payment.reversal.reason}
                                                        </Typography>
                                                        <Typography variant="caption" color="text.secondary">
                                                            {formatDhakaDateTime(payment.reversal.reversedAt)}
                                                        </Typography>
                                                    </Box>
                                                ) : (
                                                    '—'
                                                )}
                                            </TableCell>
                                            <TableCell align="right">
                                                <Button
                                                    size="small"
                                                    color="error"
                                                    variant="outlined"
                                                    disabled={payment.isReversed}
                                                    onClick={() => openReverseModal(payment)}
                                                >
                                                    Reverse
                                                </Button>
                                            </TableCell>
                                        </TableRow>
                                    ))
                                )}
                            </TableBody>
                        </Table>
                    </Box>
                </CardContent>
            </Card>

            {/* Reverse Confirmation Dialog */}
            <Dialog open={Boolean(reversingPayment)} onClose={() => !reverseState.isLoading && setReversingPayment(null)} fullWidth maxWidth="sm">
                <DialogTitle>Reverse Payment</DialogTitle>
                <DialogContent>
                    {reversingPayment && (
                        <Stack spacing={2} mt={1}>
                            <Typography variant="body2">
                                Reversing Receipt{' '}
                                <strong style={{ fontFamily: 'monospace' }}>{reversingPayment.receiptNumber}</strong> for{' '}
                                <strong>{formatBdt(reversingPayment.amount)}</strong> (Branch:{' '}
                                {reversingPayment.branchName}).
                            </Typography>
                            <TextField
                                label="Reversal Reason"
                                required
                                multiline
                                minRows={2}
                                value={reversalReason}
                                onChange={(e) => setReversalReason(e.target.value)}
                                placeholder="Explain why this payment is being reversed"
                            />
                            {(reversalError || reverseState.isError) && (
                                <Alert severity="error">{reversalError || reverseState.errorMessage}</Alert>
                            )}
                        </Stack>
                    )}
                </DialogContent>
                <DialogActions>
                    <Button disabled={reverseState.isLoading} onClick={() => setReversingPayment(null)}>
                        Cancel
                    </Button>
                    <Button
                        color="error"
                        variant="contained"
                        disabled={reverseState.isLoading}
                        onClick={handleConfirmReverse}
                    >
                        {reverseState.isLoading ? 'Reversing...' : 'Confirm Reverse'}
                    </Button>
                </DialogActions>
            </Dialog>
        </Stack>
    );
};

export default StudentDetailsPage;
