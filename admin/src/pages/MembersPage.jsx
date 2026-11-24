import { useEffect, useState } from "react";
import { Table, Button, Space, message, Tag } from "antd";
import { ReloadOutlined, UserOutlined } from "@ant-design/icons";
import { getMembers } from "../services/memberService";

function MembersPage() {
  const [data, setData] = useState([]);
  const [loading, setLoading] = useState(false);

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

      <Space style={{ marginBottom: 16 }}>
        <Button icon={<ReloadOutlined />} onClick={load}>Tải lại danh sách</Button>
      </Space>

      <Table 
        rowKey="id" 
        loading={loading} 
        columns={columns} 
        dataSource={data} 
        pagination={{ pageSize: 10 }} 
      />
    </main>
  );
}

export default MembersPage;