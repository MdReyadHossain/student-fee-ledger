import { forwardRef, ReactNode, SyntheticEvent } from 'react';
import { useDispatch, useSelector } from 'react-redux';
import { Alert, AlertProps, Snackbar, SnackbarCloseReason, useTheme } from 'convertupleads-theme';
import { RootState } from '../../../state/store';
import { clearSnackbar } from '../../../state/features/snackbar/snackbarSlice';

interface CustomAlertProps extends AlertProps {
    children: ReactNode;
}

const CustomAlert = forwardRef<HTMLDivElement, CustomAlertProps>((props, ref) => {
    const { children, ...rest } = props;

    return (
        <Alert elevation={6} ref={ref} variant='filled' {...rest}>
            {children}
        </Alert>
    );
});

CustomAlert.displayName = 'CustomAlert';

const ErrorSnackbar = () => {
    const theme = useTheme();
    const dispatch = useDispatch();
    const { snackbarKey, isErrorSnackbarOpen, errorMessage } = useSelector(({ snackbar }: RootState) => snackbar);

    const handleClose = (_event: Event | SyntheticEvent<Element>, reason?: SnackbarCloseReason) => {
        if (reason === 'clickaway') {
            return;
        }
        dispatch(clearSnackbar());
    };

    return (
        <Snackbar
            key={snackbarKey}
            open={isErrorSnackbarOpen}
            sx={{ minWidth: 300, maxWidth: 400 }}
            anchorOrigin={{ horizontal: 'right', vertical: 'bottom' }}
            // TransitionComponent={SlideRight}
            autoHideDuration={4000}
            onClose={handleClose}
        >
            <CustomAlert
                onClose={() => dispatch(clearSnackbar())}
                severity='error'
                sx={{ width: '100%', color: theme.palette.error.contrastText }}
            >
                {errorMessage}
            </CustomAlert>
        </Snackbar>
    );
};

export default ErrorSnackbar;
