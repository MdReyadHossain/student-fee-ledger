import React from 'react';
import { Alert, Box, Button, Container, Paper, Typography } from '@mui/material';

interface ErrorBoundaryProps {
    children: React.ReactNode;
}

interface ErrorBoundaryState {
    hasError: boolean;
    errorMessage: string;
}

export default class ErrorBoundary extends React.Component<ErrorBoundaryProps, ErrorBoundaryState> {
    constructor(props: ErrorBoundaryProps) {
        super(props);
        this.state = { hasError: false, errorMessage: '' };
    }

    static getDerivedStateFromError(error: Error): ErrorBoundaryState {
        return {
            hasError: true,
            errorMessage: error?.message || 'An unexpected application error occurred.',
        };
    }

    componentDidCatch(error: Error, info: React.ErrorInfo): void {
        console.error('Unhandled React ErrorBoundary error:', error, info.componentStack);
    }

    handleReload = () => {
        this.setState({ hasError: false, errorMessage: '' });
        window.location.href = '/';
    };

    render() {
        if (this.state.hasError) {
            return (
                <Container maxWidth="sm" sx={{ py: 8 }}>
                    <Paper elevation={2} sx={{ p: 4 }}>
                        <Typography variant="h5" fontWeight={700} gutterBottom>
                            Something went wrong
                        </Typography>
                        <Alert severity="error" sx={{ my: 2 }}>
                            {this.state.errorMessage}
                        </Alert>
                        <Box mt={2}>
                            <Button variant="contained" onClick={this.handleReload}>
                                Reload Application
                            </Button>
                        </Box>
                    </Paper>
                </Container>
            );
        }

        return this.props.children;
    }
}
