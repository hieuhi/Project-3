import { useEffect, useState, useMemo } from "react";
import { Table, Button, Space, message, Tag, Input, Select } from "antd";
import { ReloadOutlined, SearchOutlined } from "@ant-design/icons";
import { getMembers } from "../services/memberService";

function MembersPage() {
  const [data, setData] = useState([]);
  const [loading, setLoading] = useState(false);

  // State cho Tìm kiếm và Lọc
  const [searchText, setSearchText] = useState("");
  const [statusFilter, setStatusFilter] = useState("all");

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

      // 2. Tìm kiếm theo từ khóa (Username, FullName, Email)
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
            dataSource={filteredData} /* Dùng data đã qua lọc */
            pagination={{ pageSize: 10 }}
        />
      </main>
  );
}

export default MembersPage;