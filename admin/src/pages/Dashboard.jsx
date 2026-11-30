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

        // Gọi song song 4 API để lấy dữ liệu thống kê
        const [sitesRes, membersRes, queriesRes, programmesRes] = await Promise.allSettled([
          apiRequest("/api/heritage-sites"),
          apiRequest("/api/members"),
          apiRequest("/api/queries"),
          apiRequest("/api/programmes"),
        ]);

        // Hàm phụ trợ đếm số lượng (hỗ trợ cả mảng hoặc phân trang)
        const getCount = (res) => {
          if (res.status !== "fulfilled" || !res.value) return 0;
          const data = res.value;
          if (Array.isArray(data)) return data.length;
          if (data.items) return data.items.length;
          return 0;
        };

        // Xử lý danh sách câu hỏi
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
            queries: queryList.filter((q) => q.status === "Pending" || !q.response).length,
            programmes: getCount(programmesRes),
          });

          // Lấy 5 câu hỏi mới nhất
          setRecentQueries(queryList.slice(0, 5));
        }
      } catch (err) {
        if (err.status === 401 || err.status === 403) {
          onUnauthorized();
          return;
        }
        if (mounted) {
          setError(err.message || "Không thể tải dữ liệu Dashboard.");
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
    { title: "Tiêu đề", dataIndex: "subject", key: "subject", ellipsis: true },
    { title: "Người gửi", dataIndex: ["user", "username"], key: "user", render: (text) => text || "Khách" },
    {
      title: "Trạng thái",
      dataIndex: "status",
      key: "status",
      render: (status) => (
          <Tag color={status === "Pending" || !status ? "orange" : "green"}>
            {status === "Pending" || !status ? "Chờ xử lý" : "Đã trả lời"}
          </Tag>
      ),
    },
    {
      title: "Ngày gửi",
      dataIndex: "createdAt",
      key: "createdAt",
      render: (val) => val ? new Date(val).toLocaleDateString("vi-VN") : "N/A"
    },
  ];

  return (
      <main className="admin-main">
        <div className="page-heading">
          <div>
            <span className="page-kicker">ADMINISTRATION</span>
            <h1>Dashboard</h1>
            <p>
              Chào mừng trở lại, <strong>{authUser?.username}</strong>. Dưới đây là tình hình hoạt động của hệ thống.
            </p>
          </div>
        </div>

        {loading && (
            <div className="status-card" style={{ textAlign: 'center', padding: '50px' }}>
              <Spin size="large" tip="Đang tải dữ liệu..." />
            </div>
        )}

        {error && <div className="error-card">{error}</div>}

        {!loading && !error && (
            <>
              {/* Khối Thống kê */}
              <Row gutter={[16, 16]} style={{ marginBottom: 24 }}>
                <Col xs={24} sm={12} lg={6}>
                  <Card bordered={false} style={{ borderRadius: 8, boxShadow: "0 2px 8px rgba(0,0,0,0.05)" }}>
                    <Statistic
                        title="Tổng số Di sản"
                        value={stats.sites}
                        prefix={<GlobalOutlined style={{ color: "#1890ff" }} />}
                        valueStyle={{ color: "#1890ff", fontWeight: "bold" }}
                    />
                  </Card>
                </Col>
                <Col xs={24} sm={12} lg={6}>
                  <Card bordered={false} style={{ borderRadius: 8, boxShadow: "0 2px 8px rgba(0,0,0,0.05)" }}>
                    <Statistic
                        title="Thành viên đăng ký"
                        value={stats.members}
                        prefix={<TeamOutlined style={{ color: "#52c41a" }} />}
                        valueStyle={{ color: "#52c41a", fontWeight: "bold" }}
                    />
                  </Card>
                </Col>
                <Col xs={24} sm={12} lg={6}>
                  <Card bordered={false} style={{ borderRadius: 8, boxShadow: "0 2px 8px rgba(0,0,0,0.05)" }}>
                    <Statistic
                        title="Câu hỏi chờ trả lời"
                        value={stats.queries}
                        prefix={<MessageOutlined style={{ color: "#faad14" }} />}
                        valueStyle={{ color: "#faad14", fontWeight: "bold" }}
                    />
                  </Card>
                </Col>
                <Col xs={24} sm={12} lg={6}>
                  <Card bordered={false} style={{ borderRadius: 8, boxShadow: "0 2px 8px rgba(0,0,0,0.05)" }}>
                    <Statistic
                        title="Chương trình sự kiện"
                        value={stats.programmes}
                        prefix={<CalendarOutlined style={{ color: "#eb2f96" }} />}
                        valueStyle={{ color: "#eb2f96", fontWeight: "bold" }}
                    />
                  </Card>
                </Col>
              </Row>

              {/* Khối Câu hỏi mới nhất & Trạng thái */}
              <Row gutter={[16, 16]}>
                <Col xs={24} lg={16}>
                  <Card
                      title={<Space><MessageOutlined /> Câu hỏi mới nhất từ người dùng</Space>}
                      bordered={false}
                      style={{ borderRadius: 8, boxShadow: "0 2px 8px rgba(0,0,0,0.05)" }}
                  >
                    <Table
                        dataSource={recentQueries}
                        columns={queryColumns}
                        rowKey="id"
                        pagination={false}
                        size="small"
                        locale={{ emptyText: "Chưa có câu hỏi nào." }}
                    />
                  </Card>
                </Col>

                <Col xs={24} lg={8}>
                  <Card
                      title="Trạng thái Hệ thống"
                      bordered={false}
                      style={{ borderRadius: 8, boxShadow: "0 2px 8px rgba(0,0,0,0.05)", height: "100%" }}
                  >
                    <Space direction="vertical" size="middle" style={{ width: "100%" }}>
                      <div style={{ display: "flex", justifyContent: "space-between" }}>
                        <Text>API Backend</Text>
                        <Tag color="success">Hoạt động</Tag>
                      </div>
                      <div style={{ display: "flex", justifyContent: "space-between" }}>
                        <Text>Database Azure</Text>
                        <Tag color="success">Ổn định</Tag>
                      </div>
                      <div style={{ display: "flex", justifyContent: "space-between" }}>
                        <Text>Dịch vụ Email</Text>
                        <Tag color="processing">Sẵn sàng</Tag>
                      </div>
                      <div style={{ marginTop: 16 }}>
                        <Text type="secondary" style={{ fontSize: 12 }}>
                          Hệ thống đang chạy trên môi trường Production (Azure Cloud).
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