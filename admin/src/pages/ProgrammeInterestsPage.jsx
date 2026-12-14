import { useEffect, useState } from "react";
import { Table, Button, Space, message, Tag, Popconfirm } from "antd";
import { ReloadOutlined, CheckOutlined, CloseOutlined } from "@ant-design/icons";
import dayjs from "dayjs";
import { getAllInterests, updateInterestStatus } from "../services/interactionService";

const STATUS_MAP = {
  0: { color: "orange", text: "Pending" },
  1: { color: "green", text: "Approved" },
  2: { color: "red", text: "Rejected" },
  3: { color: "default", text: "Cancelled" },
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
      message.error(err.message || "Failed to load data");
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
      message.success("Status updated");
      load();
    } catch (err) {
      message.error(err.message || "Failed to update");
    }
  }

  const columns = [
    { title: "ID", dataIndex: "id", width: 60 },
    { title: "Event", dataIndex: "programmeTitle" },
    { 
      title: "Registrant", 
      render: (_, r) => (
        <div>
          <b>{r.username}</b><br />
          <small style={{ color: "#888" }}>{r.email}</small>
        </div>
      )
    },
    { title: "Phone Number", dataIndex: "phoneNumber" },
    { 
      title: "Message", 
      dataIndex: "message",
      ellipsis: true,
    },
    { 
      title: "Registered Date", 
      dataIndex: "createdAt",
      width: 150,
      render: (val) => dayjs(val).format("DD/MM/YYYY HH:mm")
    },
    {
      title: "Status",
      dataIndex: "status",
      width: 120,
      render: (val) => {
        const s = STATUS_MAP[val] || STATUS_MAP[0];
        return <Tag color={s.color}>{s.text}</Tag>;
      },
    },
    {
      title: "Actions",
      width: 200,
      render: (_, r) => (
        <Space>
          {r.status === 0 && (
            <>
              <Popconfirm title="Approve this registration?" onConfirm={() => handleUpdateStatus(r.id, 1)}>
                <Button type="primary" size="small" icon={<CheckOutlined />}>Approve</Button>
              </Popconfirm>
              <Popconfirm title="Reject this registration?" onConfirm={() => handleUpdateStatus(r.id, 2)}>
                <Button danger size="small" icon={<CloseOutlined />}>Reject</Button>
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
          <span className="page-kicker">EVENT MANAGEMENT</span>
          <h1>Event Registration Approvals</h1>
          <p>Review and approve user registrations for programmes</p>
        </div>
      </div>

      <Space style={{ marginBottom: 16 }}>
        <Button icon={<ReloadOutlined />} onClick={load}>Reload</Button>
      </Space>

      <Table rowKey="id" loading={loading} columns={columns} dataSource={data} pagination={{ pageSize: 10 }} scroll={{ x: "max-content" }} />
    </main>
  );
}

export default ProgrammeInterestsPage;