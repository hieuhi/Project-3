import { useEffect, useState, useMemo } from "react";
import {
  Table, Button, Space, message, Tag, Input, Select,
  Modal, Descriptions, Typography
} from "antd";
import { ReloadOutlined, SearchOutlined, EyeOutlined, UserOutlined, MailOutlined, PhoneOutlined } from "@ant-design/icons";
import { getMembers } from "../services/memberService";

const { Title, Text } = Typography;

function MembersPage() {
  const [data, setData] = useState([]);
  const [loading, setLoading] = useState(false);

  // State cho Tìm kiếm và Lọc
  const [searchText, setSearchText] = useState("");
  const [statusFilter, setStatusFilter] = useState("all");

  // State cho Modal Xem chi tiết
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [selectedMember, setSelectedMember] = useState(null);

  async function load() {
    setLoading(true);
    try {
      const res = await getMembers();
      setData(res || []);
    } catch (err) {
      message.error(err.message || "Tải danh sách thành viên thất bại");
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => {
    load();
  }, []);

  // Logic Tìm kiếm & Lọc
  const filteredData = useMemo(() => {
    return data.filter((item) => {
      // 1. Lọc theo trạng thái
      if (statusFilter === "active" && !item.isActive) return false;
      if (statusFilter === "locked" && item.isActive) return false;

      // 2. Tìm kiếm theo từ khóa
      if (searchText) {
        const lowerSearch = searchText.toLowerCase();
        const matchUsername = (item.username || "").toLowerCase().includes(lowerSearch);
        const matchFullName = (item.fullName || "").toLowerCase().includes(lowerSearch);
        const matchEmail = (item.email || "").toLowerCase().includes(lowerSearch);

        if (!matchUsername && !matchFullName && !matchEmail) return false;
      }

      return true;
    });
  }, [data, searchText, statusFilter]);

  // Hàm mở Modal xem chi tiết
  const showMemberDetail = (record) => {
    setSelectedMember(record);
    setIsModalOpen(true);
  };

  const columns = [
    { title: "ID", dataIndex: "id", width: 60 },
    {
      title: "Tên đăng nhập",
      dataIndex: "username",
      render: (text) => <b>{text}</b>
    },
    { title: "Họ và Tên", dataIndex: "fullName" },
    { title: "Email", dataIndex: "email" },
    { title: "Số điện thoại", dataIndex: "phoneNumber" },
    { title: "Nghề nghiệp", dataIndex: "occupation" },
    {
      title: "Trạng thái",
      dataIndex: "isActive",
      width: 120,
      render: (v) => (v ? <Tag color="green">Hoạt động</Tag> : <Tag color="red">Bị khóa</Tag>),
    },
    {
      title: "Ngày đăng ký",
      dataIndex: "createdAt",
      width: 150,
      render: (val) => new Date(val).toLocaleDateString("vi-VN"),
    },
    {
      title: "Hành động",
      width: 130,
      align: "center",
      render: (_, record) => (
          <Button
              type="primary"
              ghost
              icon={<EyeOutlined />}
              size="small"
              onClick={() => showMemberDetail(record)}
          >
            Chi tiết
          </Button>
      )
    }
  ];

  return (
      <main className="admin-main">
        <div className="page-heading">
          <div>
            <span className="page-kicker">QUẢN LÝ HỆ THỐNG</span>
            <h1>Danh sách Thành viên</h1>
            <p>Xem thông tin tài khoản của những người dùng đã đăng ký trên website</p>
          </div>
        </div>

        {/* Thanh công cụ: Tìm kiếm, Lọc, Tải lại */}
        <Space style={{ marginBottom: 16, width: "100%", justifyContent: "space-between", flexWrap: "wrap" }}>
          <Space wrap>
            <Input.Search
                placeholder="Tìm theo tên, email, username..."
                allowClear
                enterButton={<SearchOutlined />}
                style={{ width: 300 }}
                onChange={(e) => setSearchText(e.target.value)}
            />
            <Select
                defaultValue="all"
                style={{ width: 150 }}
                onChange={(val) => setStatusFilter(val)}
            >
              <Select.Option value="all">Tất cả trạng thái</Select.Option>
              <Select.Option value="active">Hoạt động</Select.Option>
              <Select.Option value="locked">Bị khóa</Select.Option>
            </Select>
          </Space>

          <Button icon={<ReloadOutlined />} onClick={load}>Tải lại danh sách</Button>
        </Space>

        <Table
            rowKey="id"
            loading={loading}
            columns={columns}
            dataSource={filteredData}
            pagination={{ pageSize: 10 }}
        />

        {/* Modal Xem Chi Tiết Thành Viên */}
        <Modal
            title={<Space><UserOutlined /> Hồ sơ Thành viên</Space>}
            open={isModalOpen}
            onCancel={() => setIsModalOpen(false)}
            footer={[
              <Button key="close" type="primary" onClick={() => setIsModalOpen(false)}>
                Đóng
              </Button>
            ]}
            width={600}
        >
          {selectedMember && (
              <div style={{ marginTop: 20 }}>
                <div style={{ textAlign: "center", marginBottom: 24 }}>
                  <div style={{
                    width: 80, height: 80, borderRadius: "50%", background: "#1890ff",
                    color: "white", fontSize: 32, lineHeight: "80px", margin: "0 auto 12px"
                  }}>
                    {(selectedMember.fullName || selectedMember.username || "U").charAt(0).toUpperCase()}
                  </div>
                  <Title level={4} style={{ margin: 0 }}>
                    {selectedMember.fullName || "Chưa cập nhật tên"}
                  </Title>
                  <Text type="secondary">@{selectedMember.username}</Text>
                </div>

                <Descriptions bordered column={1} size="middle">
                  <Descriptions.Item label={<Space><MailOutlined /> Email</Space>}>
                    {selectedMember.email || "N/A"}
                  </Descriptions.Item>
                  <Descriptions.Item label={<Space><PhoneOutlined /> Điện thoại</Space>}>
                    {selectedMember.phoneNumber || "Chưa cập nhật"}
                  </Descriptions.Item>
                  <Descriptions.Item label="Nghề nghiệp">
                    {selectedMember.occupation || "Chưa cập nhật"}
                  </Descriptions.Item>
                  <Descriptions.Item label="Trạng thái">
                    {selectedMember.isActive ? <Tag color="green">Hoạt động</Tag> : <Tag color="red">Bị khóa</Tag>}
                  </Descriptions.Item>
                  <Descriptions.Item label="Ngày tham gia">
                    {selectedMember.createdAt ? new Date(selectedMember.createdAt).toLocaleString("vi-VN") : "N/A"}
                  </Descriptions.Item>
                  <Descriptions.Item label="Mã hệ thống (ID)">
                    #{selectedMember.id}
                  </Descriptions.Item>
                </Descriptions>
              </div>
          )}
        </Modal>
      </main>
  );
}

export default MembersPage;