import { useEffect, useState, useMemo } from "react";
import { 
  Table, Button, Space, message, Tag, Input, Select, 
  Modal, Descriptions, Typography, Popconfirm
} from "antd";
import { ReloadOutlined, SearchOutlined, EyeOutlined, UserOutlined, MailOutlined, PhoneOutlined, LockOutlined, UnlockOutlined } from "@ant-design/icons";
import { getMembers, updateMemberStatus } from "../services/memberService";

const { Title, Text } = Typography;

function MembersPage() {
  const [data, setData] = useState([]);
  const [loading, setLoading] = useState(false);
  
  // State for Search and Filter
  const [searchText, setSearchText] = useState("");
  const [statusFilter, setStatusFilter] = useState("all");

  // State for Detail Modal
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [selectedMember, setSelectedMember] = useState(null);

  async function load() {
    setLoading(true);
    try {
      const res = await getMembers();
      setData(res || []);
    } catch (err) {
      message.error(err.message || "Failed to load member list");
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => {
    load();
  }, []);

  // Search & Filter Logic
  const filteredData = useMemo(() => {
    return data.filter((item) => {
      // 1. Filter by status
      if (statusFilter === "active" && !item.isActive) return false;
      if (statusFilter === "locked" && item.isActive) return false;

      // 2. Search by keyword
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

  // Open Detail Modal
  const showMemberDetail = (record) => {
    setSelectedMember(record);
    setIsModalOpen(true);
  };

  async function handleToggleStatus(record) {
    try {
      const nextActive = !record.isActive;
      await updateMemberStatus(record.id, nextActive);
      message.success(nextActive ? "Member account unlocked." : "Member account locked.");
      load();
    } catch (err) {
      message.error(err.message || "Failed to update member status.");
    }
  }

  const columns = [
    { title: "ID", dataIndex: "id", width: 60 },
    {
      title: "Username",
      dataIndex: "username",
      render: (text) => <b>{text}</b>
    },
    { title: "Full Name", dataIndex: "fullName" },
    { title: "Email", dataIndex: "email" },
    { title: "Phone Number", dataIndex: "phoneNumber" },
    { title: "Occupation", dataIndex: "occupation" },
    {
      title: "Status",
      dataIndex: "isActive",
      width: 120,
      render: (v) => (v ? <Tag color="green">Active</Tag> : <Tag color="red">Locked</Tag>),
    },
    {
      title: "Registered Date",
      dataIndex: "createdAt",
      width: 150,
      render: (val) => new Date(val).toLocaleDateString("en-US"),
    },
    {
      title: "Actions",
      width: 210,
      align: "center",
      render: (_, record) => (
        <Space>
          <Button 
            type="primary" 
            ghost 
            icon={<EyeOutlined />} 
            size="small"
            onClick={() => showMemberDetail(record)}
          >
            Details
          </Button>
          <Popconfirm
            title={record.isActive ? "Lock this account?" : "Unlock this account?"}
            description={
              record.isActive
                ? "The user will be signed out immediately."
                : "The user will be able to sign in again."
            }
            onConfirm={() => handleToggleStatus(record)}
            okText="Confirm"
            cancelText="Cancel"
          >
            <Button
              danger={record.isActive}
              icon={record.isActive ? <LockOutlined /> : <UnlockOutlined />}
              size="small"
            >
              {record.isActive ? "Lock" : "Unlock"}
            </Button>
          </Popconfirm>
        </Space>
      )
    }
  ];

  return (
    <main className="admin-main">
      <div className="page-heading">
        <div>
          <span className="page-kicker">SYSTEM MANAGEMENT</span>
          <h1>Member List</h1>
          <p>View account information of registered website users</p>
        </div>
      </div>

      {/* Toolbar: Search, Filter, Reload */}
      <Space style={{ marginBottom: 16, width: "100%", justifyContent: "space-between", flexWrap: "wrap" }}>
        <Space wrap>
          <Input.Search 
            placeholder="Search by name, email, username..." 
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
            <Select.Option value="all">All Statuses</Select.Option>
            <Select.Option value="active">Active</Select.Option>
            <Select.Option value="locked">Locked</Select.Option>
          </Select>
        </Space>
        
        <Button icon={<ReloadOutlined />} onClick={load}>Reload List</Button>
      </Space>

      <Table
        rowKey="id"
        loading={loading}
        columns={columns}
        scroll={{ x: "max-content" }}
        dataSource={filteredData}
        pagination={{ pageSize: 10 }}
      />

      {/* Member Detail Modal */}
      <Modal
        title={<Space><UserOutlined /> Member Profile</Space>}
        open={isModalOpen}
        onCancel={() => setIsModalOpen(false)}
        footer={[
          <Button key="close" type="primary" onClick={() => setIsModalOpen(false)}>
            Close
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
                {selectedMember.fullName || "Name not updated"}
              </Title>
              <Text type="secondary">@{selectedMember.username}</Text>
            </div>

            <Descriptions bordered column={1} size="middle">
              <Descriptions.Item label={<Space><MailOutlined /> Email</Space>}>
                {selectedMember.email || "N/A"}
              </Descriptions.Item>
              <Descriptions.Item label={<Space><PhoneOutlined /> Phone</Space>}>
                {selectedMember.phoneNumber || "Not updated"}
              </Descriptions.Item>
              <Descriptions.Item label="Date of Birth">
                {selectedMember.dateOfBirth ? new Date(selectedMember.dateOfBirth).toLocaleDateString("en-US") : <Text type="danger">Not updated</Text>}
              </Descriptions.Item>
              <Descriptions.Item label="Occupation">
                {selectedMember.occupation || "Not updated"}
              </Descriptions.Item>
              <Descriptions.Item label="Status">
                {selectedMember.isActive ? <Tag color="green">Active</Tag> : <Tag color="red">Locked</Tag>}
              </Descriptions.Item>
              <Descriptions.Item label="Joined Date">
                {selectedMember.createdAt ? new Date(selectedMember.createdAt).toLocaleString("en-US") : "N/A"}
              </Descriptions.Item>
              <Descriptions.Item label="System ID">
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
