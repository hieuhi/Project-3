function Sidebar({ currentPage, onNavigate, isOpen, pendingQueryCount = 0 }) {
  return (
    <aside className={`admin-sidebar${isOpen ? " open" : ""}`}>
      <div className="sidebar-heading">ADMIN MENU</div>

      <nav className="sidebar-nav">
        <button
          type="button"
          className={
            currentPage === "dashboard" ? "sidebar-item active" : "sidebar-item"
          }
          onClick={() => onNavigate("dashboard")}
        >
          <span>▣</span>
          Dashboard
        </button>

        <button
          type="button"
          className={
            currentPage === "heritage-sites" ? "sidebar-item active" : "sidebar-item"
          }
          onClick={() => onNavigate("heritage-sites")}
        >
          <span>◆</span>
          Heritage Sites
        </button>

        <button
          type="button"
          className={currentPage === "categories" ? "sidebar-item active" : "sidebar-item"}
          onClick={() => onNavigate("categories")}
        >
          <span>◈</span>
          Categories
        </button>

        <button
          type="button"
          className={currentPage === "other-locations" ? "sidebar-item active" : "sidebar-item"}
          onClick={() => onNavigate("other-locations")}
        >
          <span>◈</span>
          Other Locations
        </button>

        <button
          type="button"
          className={currentPage === "programmes" ? "sidebar-item active" : "sidebar-item"}
          onClick={() => onNavigate("programmes")}
        >
          <span>◈</span>
          Programmes
        </button>

        <button
          type="button"
          className={currentPage === "gallery" ? "sidebar-item active" : "sidebar-item"}
          onClick={() => onNavigate("gallery")}
        >
          <span>◈</span>
          Gallery
        </button>

        <button
          type="button"
          className={currentPage === "queries" ? "sidebar-item active" : "sidebar-item"}
          onClick={() => onNavigate("queries")}
        >
          <span>💬</span>
          <span className="sidebar-item-label">Queries</span>
          {pendingQueryCount > 0 && (
            <span
              className="sidebar-badge"
              aria-label={`${pendingQueryCount} pending queries`}
            >
              {pendingQueryCount > 99 ? "99+" : pendingQueryCount}
            </span>
          )}
        </button>

        <button
          type="button"
          className={currentPage === "about-us" ? "sidebar-item active" : "sidebar-item"}
          onClick={() => onNavigate("about-us")}
        >
          <span>ℹ</span>
          About Us
        </button>

        <button
          type="button"
          className={currentPage === "contact-us" ? "sidebar-item active" : "sidebar-item"}
          onClick={() => onNavigate("contact-us")}
        >
          <span>✉</span>
          Contact Us
        </button>

        <button
          type="button"
          className={currentPage === "users" ? "sidebar-item active" : "sidebar-item"}
          onClick={() => onNavigate("users")}
        >
          <span>◉</span>
          Users
        </button>

        <button
          type="button"
          className={currentPage === "audit-logs" ? "sidebar-item active" : "sidebar-item"}
          onClick={() => onNavigate("audit-logs")}
        >
          <span>🛡</span>
          Audit Logs
        </button>

        <button type="button" className="sidebar-item" disabled>
          <span>⚙</span>
          Settings
        </button>
      </nav>

      <div className="sidebar-footer">
        <span>Admin Panel</span>
        <small>v1.0</small>
      </div>
    </aside>
  );
}

export default Sidebar;
