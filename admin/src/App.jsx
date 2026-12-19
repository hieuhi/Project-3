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
import AuditLogsPage from "./pages/AuditLogsPage";

import { fetchAuthUser, logout } from "./services/authService";
import { useEffect } from "react";

function App() {
  const [authUser, setAuthUser] = useState(null);
  const [checkingSession, setCheckingSession] = useState(true);
  const [menuOpen, setMenuOpen] = useState(false);
  const [page, setPage] = useState("dashboard");

  useEffect(() => {
    let active = true;
    fetchAuthUser()
      .then((user) => {
        if (!active) return;
        setAuthUser(user);
        setPage(user ? "dashboard" : "login");
      })
      .finally(() => {
        if (active) setCheckingSession(false);
      });
    return () => {
      active = false;
    };
  }, []);

  const handleLoginSuccess = useCallback((user) => {
    setAuthUser(user);
    setPage("dashboard");
  }, []);

  const handleLogout = useCallback(async () => {
    await logout();
    setAuthUser(null);
    setPage("login");
  }, []);

  const handleUnauthorized = useCallback(async () => {
    await logout();
    setAuthUser(null);
    setPage("login");
  }, []);

  if (checkingSession) {
    return (
      <div className="admin-app login-layout" style={{ display: "grid", placeItems: "center", minHeight: "100vh" }}>
        <span>Checking session...</span>
      </div>
    );
  }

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
        {page === "audit-logs" && <AuditLogsPage />}
      </div>

      <Footer />
    </div>
  );
}

export default App;
