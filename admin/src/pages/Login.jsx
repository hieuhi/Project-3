import { useState } from "react";
import {
  getAuthUser,
  login,
  saveToken,
} from "../services/authService";

function Login({ onLoginSuccess }) {
  const [username, setUsername] =
    useState("");

  const [password, setPassword] =
    useState("");

  const [error, setError] =
    useState("");

  const [loading, setLoading] =
    useState(false);

  async function handleSubmit(event) {
    event.preventDefault();

    setError("");

    const cleanUsername =
      username.trim();

    if (!cleanUsername) {
      setError("Username is required.");
      return;
    }

    if (!password) {
      setError("Password is required.");
      return;
    }

    try {
      setLoading(true);

      const result = await login(
        cleanUsername,
        password
      );

      if (!result?.token) {
        throw new Error(
          "Login succeeded but no JWT token was returned."
        );
      }

      saveToken(result.token);

      const user = getAuthUser();

      if (!user) {
        throw new Error(
          "Unable to read the authentication token."
        );
      }

      if (user.role !== "Admin") {
        localStorage.removeItem(
          "eproject_admin_token"
        );

        throw new Error(
          "This account does not have Admin access."
        );
      }

      onLoginSuccess(user);
    } catch (err) {
      setError(
        err.message ||
          "Unable to login."
      );
    } finally {
      setLoading(false);
    }
  }

  return (
    <main className="admin-login-page">
      <section className="login-card">
        <div className="login-icon">
          EP
        </div>

        <h1>Admin Portal</h1>

        <p className="login-description">
          Sign in with an Admin account
          to access the administration system.
        </p>

        <form
          className="login-form"
          onSubmit={handleSubmit}
        >
          <label>
            Username

            <input
              type="text"
              value={username}
              onChange={(event) =>
                setUsername(
                  event.target.value
                )
              }
              placeholder="Enter username"
              autoComplete="username"
            />
          </label>

          <label>
            Password

            <input
              type="password"
              value={password}
              onChange={(event) =>
                setPassword(
                  event.target.value
                )
              }
              placeholder="Enter password"
              autoComplete="current-password"
            />
          </label>

          {error && (
            <div className="login-error">
              {error}
            </div>
          )}

          <button
            type="submit"
            className="login-submit"
            disabled={loading}
          >
            {loading
              ? "Signing in..."
              : "Sign in"}
          </button>
        </form>
      </section>
    </main>
  );
}

export default Login;