import { useEffect, useState } from "react";
import { apiRequest } from "../services/api";
import { Row, Col, Card, Statistic, Table, Tag, Spin, Typography, Space } from "antd";
import {
  GlobalOutlined,
  TeamOutlined,
  MessageOutlined,
  CalendarOutlined,
} from "@ant-design/icons";

const { Text } = Typography;

function Dashboard({ authUser, onUnauthorized }) {
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");

  const [stats, setStats] = useState({
    sites: 0,
    members: 0,
    queries: 0,
    programmes: 0,
  });
  const [recentQueries, setRecentQueries] = useState([]);

  useEffect(() => {
    let mounted = true;

    async function loadDashboardData() {
      try {
        setLoading(true);
        setError("");

        // Call APIs in parallel
        const [sitesRes, membersRes, queriesRes, programmesRes] = await Promise.allSettled([
          apiRequest("/api/heritage-sites?pageSize=100"), // Fetch max items for counting
          apiRequest("/api/members"),
          apiRequest("/api/queries"),
          apiRequest("/api/programmes"),
        ]);

        // Helper to count items (prefer totalCount if API is paginated)
        const getCount = (res) => {
          if (res.status !== "fulfilled" || !res.value) return 0;
          const data = res.value;
          if (data.totalCount !== undefined) return data.totalCount;
          if (Array.isArray(data)) return data.length;
          if (data.items) return data.items.length;
          return 0;
        };

        // Process query list
        let queryList = [];
        if (queriesRes.status === "fulfilled" && queriesRes.value) {
          queryList = Array.isArray(queriesRes.value)
              ? queriesRes.value
              : (queriesRes.value.items || []);
        }

        if (mounted) {
          setStats({
            sites: getCount(sitesRes),
            members: getCount(membersRes),
            queries: queryList.filter((q) => q.status === 0 || q.status === "Pending").length,
            programmes: getCount(programmesRes),
          });

          // Get the 5 most recent queries
          setRecentQueries(queryList.slice(0, 5));
        }
      } catch (err) {
        if (err.status === 401 || err.status === 403) {
          onUnauthorized();
          return;
        }
        if (mounted) {
          setError(err.message || "Unable to load Dashboard data.");
        }
      } finally {
        if (mounted) {
          setLoading(false);
        }
      }
    }

    loadDashboardData();

    return () => {
      mounted = false;
    };
  }, [onUnauthorized]);

  const queryColumns = [
    { title: "Subject", dataIndex: "subject", key: "subject", ellipsis: true },
    { title: "Sender", key: "user", render: (_, record) => record.username || record.user?.username || record.email || "Guest" },
    {
      title: "Status",
      dataIndex: "status",
      key: "status",
      render: (status) => (
          <Tag color={status === "Pending" || !status ? "orange" : "green"}>
            {status === "Pending" || !status ? "Pending" : "Replied"}
          </Tag>
      ),
    },
    {
      title: "Date",
      dataIndex: "createdAt",
      key: "createdAt",
      render: (val) => val ? new Date(val).toLocaleDateString("en-US") : "N/A"
    },
  ];

  return (
      <main className="admin-main">
        <div className="page-heading">
          <div>
            <span className="page-kicker">ADMINISTRATION</span>
            <h1>Dashboard</h1>
            <p>
              Welcome back, <strong>{authUser?.username}</strong>. Here is an overview of system activity.
            </p>
          </div>
        </div>

        {loading && (
            <div className="status-card" style={{ textAlign: 'center', padding: '50px' }}>
              <Spin size="large" tip="Loading data..." />
            </div>
        )}

        {error && <div className="error-card">{error}</div>}

        {!loading && !error && (
            <>
              <Row gutter={[16, 16]} style={{ marginBottom: 24 }}>
                <Col xs={24} sm={12} lg={6}>
                  <Card bordered={false} style={{ borderRadius: 8, boxShadow: "0 2px 8px rgba(0,0,0,0.05)" }}>
                    <Statistic
                        title="Total Heritage Sites"
                        value={stats.sites}
                        prefix={<GlobalOutlined style={{ color: "#1890ff" }} />}
                        valueStyle={{ color: "#1890ff", fontWeight: "bold" }}
                    />
                  </Card>
                </Col>
                <Col xs={24} sm={12} lg={6}>
                  <Card bordered={false} style={{ borderRadius: 8, boxShadow: "0 2px 8px rgba(0,0,0,0.05)" }}>
                    <Statistic
                        title="Registered Members"
                        value={stats.members}
                        prefix={<TeamOutlined style={{ color: "#52c41a" }} />}
                        valueStyle={{ color: "#52c41a", fontWeight: "bold" }}
                    />
                  </Card>
                </Col>
                <Col xs={24} sm={12} lg={6}>
                  <Card bordered={false} style={{ borderRadius: 8, boxShadow: "0 2px 8px rgba(0,0,0,0.05)" }}>
                    <Statistic
                        title="Pending Queries"
                        value={stats.queries}
                        prefix={<MessageOutlined style={{ color: "#faad14" }} />}
                        valueStyle={{ color: "#faad14", fontWeight: "bold" }}
                    />
                  </Card>
                </Col>
                <Col xs={24} sm={12} lg={6}>
                  <Card bordered={false} style={{ borderRadius: 8, boxShadow: "0 2px 8px rgba(0,0,0,0.05)" }}>
                    <Statistic
                        title="Events & Programmes"
                        value={stats.programmes}
                        prefix={<CalendarOutlined style={{ color: "#eb2f96" }} />}
                        valueStyle={{ color: "#eb2f96", fontWeight: "bold" }}
                    />
                  </Card>
                </Col>
              </Row>

              <Row gutter={[16, 16]}>
                <Col xs={24} lg={16}>
                  <Card
                      title={<Space><MessageOutlined /> Latest User Queries</Space>}
                      bordered={false}
                      style={{ borderRadius: 8, boxShadow: "0 2px 8px rgba(0,0,0,0.05)" }}
                  >
                    <Table
                        dataSource={recentQueries}
                        columns={queryColumns}
                        rowKey="id"
                        pagination={false}
                        size="small"
                        locale={{ emptyText: "No queries yet." }}
                    />
                  </Card>
                </Col>

                <Col xs={24} lg={8}>
                  <Card
                      title="System Status"
                      bordered={false}
                      style={{ borderRadius: 8, boxShadow: "0 2px 8px rgba(0,0,0,0.05)", height: "100%" }}
                  >
                    <Space direction="vertical" size="middle" style={{ width: "100%" }}>
                      <div style={{ display: "flex", justifyContent: "space-between" }}>
                        <Text>API Backend</Text>
                        <Tag color="success">Operational</Tag>
                      </div>
                      <div style={{ display: "flex", justifyContent: "space-between" }}>
                        <Text>Azure Database</Text>
                        <Tag color="success">Healthy</Tag>
                      </div>
                      <div style={{ display: "flex", justifyContent: "space-between" }}>
                        <Text>Email Service</Text>
                        <Tag color="processing">Ready</Tag>
                      </div>
                      <div style={{ marginTop: 16 }}>
                        <Text type="secondary" style={{ fontSize: 12 }}>
                          The system is running in Production (Azure Cloud).
                        </Text>
                      </div>
                    </Space>
                  </Card>
                </Col>
              </Row>
            </>
        )}
      </main>
  );
}

export default Dashboard;