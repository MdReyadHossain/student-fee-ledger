import { Navigate } from 'react-router-dom';
import LedgerLayout from '../components/layouts/LedgerLayout.tsx';
import BranchDueReportPage from '../components/ledger/BranchDueReportPage.tsx';
import DailyCollectionPage from '../components/ledger/DailyCollectionPage.tsx';
import EnrollPage from '../components/ledger/EnrollPage.tsx';
import SetupPage from '../components/ledger/SetupPage.tsx';
import StudentDetailsPage from '../components/ledger/StudentDetailsPage.tsx';
import StudentsListPage from '../components/ledger/StudentsListPage.tsx';

const publicRoutes = [
    {
        path: '/',
        element: <LedgerLayout />,
        children: [
            {
                path: '/',
                element: <Navigate to="/students" replace />,
            },
            {
                path: '/setup',
                element: <SetupPage />,
            },
            {
                path: '/enroll',
                element: <EnrollPage />,
            },
            {
                path: '/students',
                element: <StudentsListPage />,
            },
            {
                path: '/students/:studentId',
                element: <StudentDetailsPage />,
            },
            {
                path: '/collections',
                element: <DailyCollectionPage />,
            },
            {
                path: '/due-report',
                element: <BranchDueReportPage />,
            },
        ],
    },
];

export default publicRoutes;
