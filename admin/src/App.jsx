import { useCallback, useState } from "react";
import "./App.css";

import Header from "./components/Header";
import Sidebar from "./components/Sidebar";
import Footer from "./components/Footer";

import Login from "./pages/Login";
import Dashboard from "./pages/Dashboard";
import HeritageSitesPage from "./pages/HeritageSitesPage";
import CategoriesPage from "./pages/CategoriesPage";
import AboutUsPage from "./pages/AboutUsPage";
import OtherLocationsPage from "./pages/OtherLocationsPage";
import ProgrammesPage from "./pages/ProgrammesPage";
import GalleryPage from "./pages/GalleryPage";
import QueriesPage from "./pages/QueriesPage";
import ContactUsPage from "./pages/ContactUsPage";
import MembersPage from "./pages/MembersPage";

import { getAuthUser, logout } from "./services/authService";

function App() {
  const [authUser, setAuthUser] = useState(() => getAuthUser());
  const [menuOpen, setMenuOpen] = useState(false);
  const [page, setPage] = useState(() =>
    getAuthUser() ? "dashboard" : "login"
  );

  const handleLoginSuccess = useCallback((user) => {
    setAuthUser(user);
    setPage("dashboard");
  }, []);

  const handleLogout = useCallback(() => {
    logout();
    setAuthUser(null);
    setPage("login");
  }, []);

  const handleUnauthorized = useCallback(() => {
    logout();
    setAuthUser(null);
    setPage("login");
  }, []);

  const isAuthenticated = Boolean(authUser);

  if (!isAuthenticated) {
    return (
      <div className="admin-app login-layout">
        <Login onLoginSuccess={handleLoginSuccess} />
        <Footer />
      </div>
    );
  }

  return (
    <div className="admin-app">
      <Header
        authUser={authUser}
        onLogout={handleLogout}
        onToggleMenu={() => setMenuOpen((prev) => !prev)}
      />

      <div className="admin-body">
        <Sidebar
          currentPage={page}
          isOpen={menuOpen}
          onNavigate={(nextPage) => {
            setPage(nextPage);
            setMenuOpen(false);
          }}
        />

        {page === "dashboard" && (
          <Dashboard authUser={authUser} onUnauthorized={handleUnauthorized} />
        )}

        {page === "heritage-sites" && <HeritageSitesPage />}
        {page === "categories" && <CategoriesPage />}
        {page === "about-us" && <AboutUsPage />}
        {page === "other-locations" && <OtherLocationsPage />}
        {page === "programmes" && <ProgrammesPage />}
        {page === "gallery" && <GalleryPage />}
        {page === "queries" && <QueriesPage />}
        {page === "contact-us" && <ContactUsPage />}
        {page === "users" && <MembersPage />}
      </div>

      <Footer />
    </div>
  );
}

export default App;
