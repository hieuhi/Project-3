import { useEffect, useState } from "react";
import { Button, Table, Tag, message } from "antd";
import { ReloadOutlined } from "@ant-design/icons";
import { getAuditLogs } from "../services/authService";

function AuditLogsPage() {
  const [logs, setLogs] = useState([]);
  const [loading, setLoading] = useState(false);

  async function loadLogs() {
    setLoading(true);
    try {
      const data = await getAuditLogs(100);
      setLogs(Array.isArray(data) ? data : []);
    } catch (err) {
      message.error(err.message || "Failed to load audit logs.");
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => {
    loadLogs();
  }, []);

  const columns = [
    {
      title: "Time (UTC)",
      dataIndex: "createdAtUtc",
      key: "createdAtUtc",
      render: (val) => (val ? new Date(val).toLocaleString() : "-"),
      width: 180,
    },
    {
      title: "Admin",
      dataIndex: "adminUsername",
      key: "adminUsername",
      width: 120,
    },
    {
      title: "Action",
      dataIndex: "action",
      key: "action",
      width: 100,
      render: (val) => {
        const color =
          val === "DELETE" ? "red" : val === "POST" ? "green" : val === "PUT" || val === "PATCH" ? "blue" : "default";
        return <Tag color={color}>{val}</Tag>;
      },
    },
    {
      title: "Path",
      dataIndex: "path",
      key: "path",
    },
    {
      title: "Status",
      dataIndex: "statusCode",
      key: "statusCode",
      width: 90,
      render: (code) => (
        <Tag color={code >= 400 ? "volcano" : "green"}>{code}</Tag>
      ),
    },
    {
      title: "IP",
      dataIndex: "ipAddress",
      key: "ipAddress",
      width: 140,
      render: (val) => val || "-",
    },
  ];

  return (
    <main className="admin-main">
      <div className="page-heading">
        <div>
          <span className="page-kicker">SYSTEM MANAGEMENT</span>
          <h1>Audit Logs</h1>
          <p>Review recent administrative actions across the system</p>
        </div>
        <Button icon={<ReloadOutlined />} onClick={loadLogs} loading={loading}>
          Refresh
        </Button>
      </div>
      <Table
        rowKey="id"
        columns={columns}
        dataSource={logs}
        loading={loading}
        pagination={{ pageSize: 20 }}
        scroll={{ x: "max-content" }}
      />
    </main>
  );
}

export default AuditLogsPage;
