import { useEffect, useState } from "react";
import { apiRequest } from "../services/api";

function Dashboard({
  authUser,
  onUnauthorized,
}) {
  const [data, setData] =
    useState(null);

  const [loading, setLoading] =
    useState(true);

  const [error, setError] =
    useState("");

  useEffect(() => {
    let mounted = true;

    async function loadDashboard() {
      try {
        setLoading(true);
        setError("");

        const result =
          await apiRequest(
            "/api/Admin/dashboard"
          );

        if (mounted) {
          setData(result);
        }
      } catch (err) {
        if (
          err.status === 401 ||
          err.status === 403
        ) {
          onUnauthorized();
          return;
        }

        if (mounted) {
          setError(
            err.message ||
              "Unable to load dashboard."
          );
        }
      } finally {
        if (mounted) {
          setLoading(false);
        }
      }
    }

    loadDashboard();

    return () => {
      mounted = false;
    };
  }, [onUnauthorized]);

  return (
    <main className="admin-main">
      <div className="page-heading">
        <div>
          <span className="page-kicker">
            ADMINISTRATION
          </span>

          <h1>Dashboard</h1>

          <p>
            Welcome back,{" "}
            <strong>
              {authUser?.username}
            </strong>
            .
          </p>
        </div>
      </div>

      {loading && (
        <div className="status-card">
          Loading dashboard...
        </div>
      )}

      {error && (
        <div className="error-card">
          {error}
        </div>
      )}

      {!loading && !error && (
        <>
          <section className="dashboard-grid">
            <article className="dashboard-card">
              <span className="card-label">
                SYSTEM
              </span>

              <strong>
                Admin API
              </strong>

              <span className="card-value">
                Connected
              </span>
            </article>

            <article className="dashboard-card">
              <span className="card-label">
                ACCOUNT
              </span>

              <strong>
                {authUser?.username}
              </strong>

              <span className="card-value">
                {authUser?.role}
              </span>
            </article>

            <article className="dashboard-card">
              <span className="card-label">
                STATUS
              </span>

              <strong>
                Authorization
              </strong>

              <span className="card-value">
                Granted
              </span>
            </article>
          </section>

          <section className="content-card">
            <h2>
              Backend Response
            </h2>

            <p>
              The Admin Web successfully
              called:
            </p>

            <code>
              GET /api/Admin/dashboard
            </code>

            <pre>
              {JSON.stringify(
                data,
                null,
                2
              )}
            </pre>
          </section>
        </>
      )}
    </main>
  );
}

export default Dashboard;