function Header({
  authUser,
  onLogout,
}) {
  return (
    <header className="admin-header">
      <div className="admin-brand">
        <div className="brand-mark">EP</div>

        <div>
          <div className="brand-title">
            EProject
          </div>

          <div className="brand-subtitle">
            Administration
          </div>
        </div>
      </div>

      <div className="admin-user">
        <div className="user-info">
          <strong>
            {authUser?.username || "Admin"}
          </strong>

          <span>
            {authUser?.role || "Admin"}
          </span>
        </div>

        <button
          type="button"
          className="logout-button"
          onClick={onLogout}
        >
          Logout
        </button>
      </div>
    </header>
  );
}

export default Header;