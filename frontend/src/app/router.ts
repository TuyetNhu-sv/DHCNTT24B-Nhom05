import { createBrowserRouter } from 'react-router-dom';
import { AppLayout } from './layout/AppLayout';
import { NotFoundPage } from './pages/NotFoundPage';
import { PageFallback } from './pages/PageFallback';
import { RouteErrorPage } from './pages/RouteErrorPage';

export const router = createBrowserRouter([
  {
    // Guest QR flow is full-screen and does not use the back-office shell.
    path: '/t/:tableCode',
    ErrorBoundary: RouteErrorPage,
    HydrateFallback: PageFallback,
    lazy: async () => {
      const { GuestMenuPage } = await import('../features/table-session/pages/GuestMenuPage');
      return { Component: GuestMenuPage };
    },
  },
  {
    path: '/',
    Component: AppLayout,
    ErrorBoundary: RouteErrorPage,
    HydrateFallback: PageFallback,
    children: [
      {
        index: true,
        lazy: async () => {
          const { HomePage } = await import('./pages/HomePage');
          return { Component: HomePage };
        },
      },
      {
        path: '*',
        Component: NotFoundPage,
      },
    ],
  },
]);
