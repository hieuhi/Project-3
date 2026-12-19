import { createBrowserRouter } from 'react-router';
import { Layout } from './components';
import {
  AboutPage,
  ContactPage,
  EventDetailPage,
  EventsPage,
  ExplorePage,
  ForgotPasswordPage,
  GalleryPage,
  HeritageDetailPage,
  HeritageSitesPage,
  Home,
  LoginPage,
  NotFoundPage,
  ProfilePage,
  RegisterPage,
  ResetPasswordPage,
  VerifyEmailPage,
} from './pages';

export const router = createBrowserRouter([
  {
    path: '/',
    Component: Layout,
    children: [
      { index: true, Component: Home },
      { path: 'heritage-sites', Component: HeritageSitesPage },
      { path: 'heritage-sites/:slug', Component: HeritageDetailPage },
      { path: 'explore', Component: ExplorePage },
      { path: 'events', Component: EventsPage },
      { path: 'events/:slug', Component: EventDetailPage },
      { path: 'gallery', Component: GalleryPage },
      { path: 'about', Component: AboutPage },
      { path: 'contact', Component: ContactPage },
      { path: 'register', Component: RegisterPage },
      { path: 'login', Component: LoginPage },
      { path: 'forgot-password', Component: ForgotPasswordPage },
      { path: 'reset-password', Component: ResetPasswordPage },
      { path: 'verify-email', Component: VerifyEmailPage },
      { path: 'profile', Component: ProfilePage },
      { path: '*', Component: NotFoundPage },
    ],
  },
]);
