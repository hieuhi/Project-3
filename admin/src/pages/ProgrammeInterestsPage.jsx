import { useEffect, useState } from "react";
import { Table, Button, Space, message, Tag, Popconfirm } from "antd";
import { ReloadOutlined, CheckOutlined, CloseOutlined } from "@ant-design/icons";
import dayjs from "dayjs";
import { getAllInterests, updateInterestStatus } from "../services/interactionService";

const STATUS_MAP = {
  0: { color: "orange", text: "Chờ duyệt" },
  1: { color: "green", text: "Đã duyệt" },
  2: { color: "red", text: "Từ chối" },
  3: { color: "default", text: "Đã hủy" },
};

function ProgrammeInterestsPage() {
  const [data, setData] = useState([]);
  const [loading, setLoading] = useState(false);

  async function load() {
    setLoading(true);
    try {
      const res = await getAllInterests();
      setData(res || []);
    } catch (err) {
      message.error(err.message || "Tải dữ liệu thất bại");
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => {
    load();
  }, []);

  async function handleUpdateStatus(id, status) {
    try {
      await updateInterestStatus(id, status);
      message.success("Đã cập nhật trạng thái");
      load();
    } catch (err) {
      message.error(err.message || "Cập nhật thất bại");
    }
  }

  const columns = [
    { title: "ID", dataIndex: "id", width: 60 },
    { title: "Sự kiện", dataIndex: "programmeTitle" },
    { 
      title: "Người đăng ký", 
      render: (_, r) => (
        <div>
          <b>{r.username}</b><br />
          <small style={{ color: "#888" }}>{r.email}</small>
        </div>
      )
    },
    { title: "Số điện thoại", dataIndex: "phoneNumber" },
    { 
      title: "Lời nhắn", 
      dataIndex: "message",
      ellipsis: true,
    },
    { 
      title: "Ngày đăng ký", 
      dataIndex: "createdAt",
      width: 150,
      render: (val) => dayjs(val).format("DD/MM/YYYY HH:mm")
    },
    {
      title: "Trạng thái",
      dataIndex: "status",
      width: 120,
      render: (val) => {
        const s = STATUS_MAP[val] || STATUS_MAP[0];
        return <Tag color={s.color}>{s.text}</Tag>;
      },
    },
    {
      title: "Hành động",
      width: 200,
      render: (_, r) => (
        <Space>
          {r.status === 0 && (
            <>
              <Popconfirm title="Duyệt đơn này?" onConfirm={() => handleUpdateStatus(r.id, 1)}>
                <Button type="primary" size="small" icon={<CheckOutlined />}>Duyệt</Button>
              </Popconfirm>
              <Popconfirm title="Từ chối đơn này?" onConfirm={() => handleUpdateStatus(r.id, 2)}>
                <Button danger size="small" icon={<CloseOutlined />}>Từ chối</Button>
              </Popconfirm>
            </>
          )}
        </Space>
      ),
    },
  ];

  return (
    <main className="admin-main">
      <div className="page-heading">
        <div>
          <span className="page-kicker">QUẢN LÝ SỰ KIỆN</span>
          <h1>Duyệt Đăng ký Sự kiện</h1>
          <p>Xem và phê duyệt danh sách người dùng đăng ký tham gia các chương trình</p>
        </div>
      </div>

      <Space style={{ marginBottom: 16 }}>
        <Button icon={<ReloadOutlined />} onClick={load}>Tải lại</Button>
      </Space>

      <Table rowKey="id" loading={loading} columns={columns} dataSource={data} pagination={{ pageSize: 10 }} />
    </main>
  );
}

export default ProgrammeInterestsPage;