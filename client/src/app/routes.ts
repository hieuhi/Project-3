import { createBrowserRouter } from 'react-router';
import { Layout } from './components';
import {
  AboutPage,
  ContactPage,
  EventDetailPage,
  EventsPage,
  ExplorePage,
  GalleryPage,
  HeritageDetailPage,
  HeritageSitesPage,
  Home,
  LoginPage,
  NotFoundPage,
  ProfilePage,
  RegisterPage,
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
      { path: 'profile', Component: ProfilePage },
      { path: '*', Component: NotFoundPage },
    ],
  },
]);
