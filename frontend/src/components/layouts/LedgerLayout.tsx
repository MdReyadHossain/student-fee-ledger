import React, { useEffect } from 'react';
import { useDispatch, useSelector } from 'react-redux';
import { Link as RouterLink, Outlet, useLocation } from 'react-router-dom';
import {
    Alert,
    AppBar,
    Box,
    Button,
    Chip,
    Container,
    FormControl,
    MenuItem,
    Select,
    SelectChangeEvent,
    Stack,
    Toolbar,
    Typography,
} from '@mui/material';
import AccountBalanceIcon from '@mui/icons-material/AccountBalance';
import StorefrontIcon from '@mui/icons-material/Storefront';
import { AppDispatch } from '@/state/store';
import { selectActiveBranch, selectActiveBranchId, selectBranchesState } from '@/state/features/branches/branchesSelector';
import { getBranches, setActiveBranchId } from '@/state/features/branches/branchesSlice';

const NAV_ITEMS = [
    { label: 'Setup (Admin)', path: '/setup' },
    { label: 'Enroll Student', path: '/enroll' },
    { label: 'Students', path: '/students' },
    { label: 'Daily Collection', path: '/collections' },
    { label: 'Due Report', path: '/due-report' },
];

const LedgerLayout: React.FC = () => {
    const dispatch = useDispatch<AppDispatch>();
    const location = useLocation();
    const { branchList } = useSelector(selectBranchesState);
    const activeBranchId = useSelector(selectActiveBranchId);
    const activeBranch = useSelector(selectActiveBranch);

    useEffect(() => {
        dispatch(getBranches());
    }, [dispatch]);

    const handleBranchChange = (event: SelectChangeEvent<string>) => {
        const val = Number(event.target.value);
        if (Number.isInteger(val) && val > 0) {
            dispatch(setActiveBranchId(val));
        }
    };

    return (
        <Box sx={{ minHeight: '100vh', bgcolor: '#f5f7fb', display: 'flex', flexDirection: 'column' }}>
            <AppBar position="sticky" color="default" elevation={1} sx={{ bgcolor: 'background.paper' }}>
                <Container maxWidth="xl">
                    <Toolbar disableGutters sx={{ flexWrap: 'wrap', gap: 2, py: 1 }}>
                        <Stack direction="row" alignItems="center" spacing={1} sx={{ mr: 2 }}>
                            <AccountBalanceIcon color="primary" />
                            <Typography
                                variant="h6"
                                component={RouterLink}
                                to="/students"
                                sx={{
                                    fontWeight: 700,
                                    color: 'text.primary',
                                    textDecoration: 'none',
                                    whiteSpace: 'nowrap',
                                }}
                            >
                                Student Fee & Due Ledger
                            </Typography>
                        </Stack>

                        <Stack direction="row" spacing={0.5} sx={{ flexGrow: 1, flexWrap: 'wrap' }}>
                            {NAV_ITEMS.map((item) => {
                                const isActive =
                                    location.pathname === item.path ||
                                    (item.path === '/students' && location.pathname.startsWith('/students/'));
                                return (
                                    <Button
                                        key={item.path}
                                        component={RouterLink}
                                        to={item.path}
                                        variant={isActive ? 'contained' : 'text'}
                                        color={isActive ? 'primary' : 'inherit'}
                                        size="small"
                                        sx={{ textTransform: 'none', fontWeight: isActive ? 600 : 500 }}
                                    >
                                        {item.label}
                                    </Button>
                                );
                            })}
                        </Stack>

                        <Stack direction="row" alignItems="center" spacing={1.5} sx={{ flexWrap: 'wrap' }}>
                            <Chip
                                icon={<StorefrontIcon fontSize="small" />}
                                label={
                                    activeBranch
                                        ? `Active Counter: ${activeBranch.code} - ${activeBranch.name}`
                                        : 'Active Counter: None'
                                }
                                color={activeBranch ? 'primary' : 'warning'}
                                variant="outlined"
                                size="small"
                            />
                            <FormControl size="small" sx={{ minWidth: 210 }}>
                                <Select
                                    aria-label="Global Branch Selector"
                                    value={activeBranchId && branchList.data.some((b) => b.id === activeBranchId) ? String(activeBranchId) : ''}
                                    onChange={handleBranchChange}
                                    displayEmpty
                                >
                                    {branchList.data.length === 0 ? (
                                        <MenuItem value="" disabled>
                                            No branches available
                                        </MenuItem>
                                    ) : (
                                        branchList.data.map((branch) => (
                                            <MenuItem key={branch.id} value={String(branch.id)}>
                                                {branch.code} - {branch.name}
                                            </MenuItem>
                                        ))
                                    )}
                                </Select>
                            </FormControl>
                        </Stack>
                    </Toolbar>
                </Container>
            </AppBar>

            <Container maxWidth="xl" sx={{ py: 3, flexGrow: 1 }}>
                {branchList.isNetworkError && (
                    <Alert severity="error" sx={{ mb: 2 }}>
                        Cannot connect to the server. Please check if the backend is running on the configured URL.
                    </Alert>
                )}

                {branchList.isSuccess && branchList.data.length === 0 && location.pathname !== '/setup' && (
                    <Alert
                        severity="warning"
                        sx={{ mb: 2 }}
                        action={
                            <Button color="inherit" size="small" component={RouterLink} to="/setup">
                                Go to Setup
                            </Button>
                        }
                    >
                        No branches have been created yet. Create a branch in Setup first.
                    </Alert>
                )}

                <Outlet />
            </Container>
        </Box>
    );
};

export default LedgerLayout;
