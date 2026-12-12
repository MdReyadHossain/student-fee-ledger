import React, { useEffect, useState } from 'react';
import { useDispatch, useSelector } from 'react-redux';
import { Link as RouterLink } from 'react-router-dom';
import {
    Alert,
    Box,
    Button,
    Card,
    CardContent,
    Chip,
    InputAdornment,
    LinearProgress,
    Stack,
    Table,
    TableBody,
    TableCell,
    TableHead,
    TablePagination,
    TableRow,
    TextField,
    Typography,
} from '@mui/material';
import SearchIcon from '@mui/icons-material/Search';
import { formatBdt } from '@/helpers/utils/dhakaTime';
import { selectStudentsState } from '@/state/features/students/studentsSelector';
import { getStudents } from '@/state/features/students/studentsSlice';
import { AppDispatch } from '@/state/store';

const StudentsListPage: React.FC = () => {
    const dispatch = useDispatch<AppDispatch>();
    const { studentList } = useSelector(selectStudentsState);

    const [searchText, setSearchText] = useState('');
    const [page, setPage] = useState(0); // MUI TablePagination is 0-indexed
    const [perPage, setPerPage] = useState(10);

    useEffect(() => {
        dispatch(
            getStudents({
                page: page + 1,
                perPage,
                searchKey: searchText.trim(),
            })
        );
    }, [dispatch, page, perPage, searchText]);

    const handleSearchChange = (e: React.ChangeEvent<HTMLInputElement>) => {
        setSearchText(e.target.value);
        setPage(0);
    };

    return (
        <Stack spacing={3}>
            <Stack direction="row" justifyContent="space-between" alignItems="center" flexWrap="wrap" gap={2}>
                <Box>
                    <Typography variant="h5" fontWeight={700}>
                        Students
                    </Typography>
                    <Typography variant="body2" color="text.secondary">
                        Search enrolled students by name or mobile number and manage fee payments.
                    </Typography>
                </Box>
                <Button variant="contained" component={RouterLink} to="/enroll">
                    + New Enrollment
                </Button>
            </Stack>

            <Card>
                <CardContent>
                    <TextField
                        fullWidth
                        size="small"
                        label="Search by Student Name or Mobile"
                        value={searchText}
                        onChange={handleSearchChange}
                        sx={{ mb: 2 }}
                        InputProps={{
                            startAdornment: (
                                <InputAdornment position="start">
                                    <SearchIcon fontSize="small" />
                                </InputAdornment>
                            ),
                        }}
                    />

                    {studentList.isLoading && <LinearProgress sx={{ mb: 1 }} />}

                    {studentList.isError && (
                        <Alert severity="error" sx={{ mb: 2 }}>
                            {studentList.errorMessage}
                        </Alert>
                    )}

                    <Box sx={{ overflowX: 'auto' }}>
                        <Table size="small">
                            <TableHead>
                                <TableRow>
                                    <TableCell>Student Name</TableCell>
                                    <TableCell>Mobile</TableCell>
                                    <TableCell>Program</TableCell>
                                    <TableCell>Enrolled Branch</TableCell>
                                    <TableCell align="right">Total Payable</TableCell>
                                    <TableCell align="right">Total Paid</TableCell>
                                    <TableCell align="right">Due</TableCell>
                                    <TableCell align="right">Action</TableCell>
                                </TableRow>
                            </TableHead>
                            <TableBody>
                                {studentList.data.length === 0 && !studentList.isLoading ? (
                                    <TableRow>
                                        <TableCell colSpan={8} align="center" sx={{ py: 4 }}>
                                            No enrolled students found.
                                        </TableCell>
                                    </TableRow>
                                ) : (
                                    studentList.data.map((student) => (
                                        <TableRow key={student.id} hover>
                                            <TableCell>
                                                <Typography
                                                    component={RouterLink}
                                                    to={`/students/${student.id}`}
                                                    color="primary"
                                                    fontWeight={600}
                                                    sx={{ textDecoration: 'none', '&:hover': { textDecoration: 'underline' } }}
                                                >
                                                    {student.name}
                                                </Typography>
                                            </TableCell>
                                            <TableCell>{student.mobile}</TableCell>
                                            <TableCell>{student.programName}</TableCell>
                                            <TableCell>{student.branchName}</TableCell>
                                            <TableCell align="right">{formatBdt(student.totalPayable)}</TableCell>
                                            <TableCell align="right">{formatBdt(student.totalPaid)}</TableCell>
                                            <TableCell align="right">
                                                {student.due === 0 ? (
                                                    <Chip label="Paid" color="success" size="small" />
                                                ) : (
                                                    <Typography color="error.main" fontWeight={700} variant="body2">
                                                        {formatBdt(student.due)}
                                                    </Typography>
                                                )}
                                            </TableCell>
                                            <TableCell align="right">
                                                <Button
                                                    size="small"
                                                    variant="outlined"
                                                    component={RouterLink}
                                                    to={`/students/${student.id}`}
                                                >
                                                    Details
                                                </Button>
                                            </TableCell>
                                        </TableRow>
                                    ))
                                )}
                            </TableBody>
                        </Table>
                    </Box>

                    <TablePagination
                        component="div"
                        count={studentList.count}
                        page={page}
                        onPageChange={(_, newPage) => setPage(newPage)}
                        rowsPerPage={perPage}
                        onRowsPerPageChange={(e) => {
                            setPerPage(parseInt(e.target.value, 10));
                            setPage(0);
                        }}
                        rowsPerPageOptions={[5, 10, 25, 50]}
                    />
                </CardContent>
            </Card>
        </Stack>
    );
};

export default StudentsListPage;
