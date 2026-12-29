import { useEffect, useState, useMemo } from "react";
import {
  Table, Button, Space, Modal, Form, message,
  Tag, Descriptions, Input, Typography, Select
} from "antd";
import { ReloadOutlined, MessageOutlined, SearchOutlined } from "@ant-design/icons";
import dayjs from "dayjs";
import { getAll, reply } from "../services/queryService";

const { Paragraph, Text } = Typography;

const STATUS_MAP = {
  0: { color: "orange", text: "Pending" },
  1: { color: "blue", text: "In Progress" },
  2: { color: "green", text: "Replied" },
  3: { color: "default", text: "Closed" },
};

function QueriesPage({ onQueriesChanged } = {}) {
  const [data, setData] = useState([]);
  const [loading, setLoading] = useState(false);
  const [modalOpen, setModalOpen] = useState(false);
  const [selectedQuery, setSelectedQuery] = useState(null);
  const [form] = Form.useForm();

  // State for Search and Filter
  const [searchText, setSearchText] = useState("");
  const [statusFilter, setStatusFilter] = useState("all");
  const [topicFilter, setTopicFilter] = useState("all");

  async function load() {
    setLoading(true);
    try {
      const res = await getAll();
      setData(res || []);
      onQueriesChanged?.();
    } catch (err) {
      message.error(err.message || "Failed to load data");
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => {
    load();
  }, []);

  useEffect(() => {
    if (modalOpen && selectedQuery) {
      form.resetFields();
    }
  }, [modalOpen, selectedQuery, form]);

  // Search & Filter Logic
  const filteredData = useMemo(() => {
    return data.filter((item) => {
      // 1. Filter by status (cast to string to match Select value)
      if (statusFilter !== "all" && String(item.status) !== statusFilter) return false;
      if (topicFilter !== "all" && item.subject !== topicFilter) return false;

      // 2. Search by keyword (Sender, Email, Subject)
      if (searchText) {
        const lowerSearch = searchText.toLowerCase();
        const matchUsername = (item.username || "").toLowerCase().includes(lowerSearch);
        const matchEmail = (item.email || "").toLowerCase().includes(lowerSearch);
        const matchSubject = (item.subject || "").toLowerCase().includes(lowerSearch);

        if (!matchUsername && !matchEmail && !matchSubject) return false;
      }

      return true;
    });
  }, [data, searchText, statusFilter, topicFilter]);

  function openReply(record) {
    setSelectedQuery(record);
    setModalOpen(true);
  }

  async function handleSubmit() {
    try {
      const values = await form.validateFields();
      await reply(selectedQuery.id, { responseText: values.responseText });
      message.success("Reply sent successfully");
      setModalOpen(false);
      load();
      onQueriesChanged?.();
    } catch (err) {
      if (err?.errorFields) return;
      message.error(err.message || "Failed to save");
    }
  }

  const columns = [
    { title: "ID", dataIndex: "id", width: 60 },
    {
      title: "Sender",
      render: (_, r) => (
          <div>
            <b>{r.username}</b><br />
            <small style={{ color: "#888" }}>{r.email}</small>
          </div>
      )
    },
    { title: "Topic", dataIndex: "subject" },
    {
      title: "Sent Date",
      dataIndex: "createdAt",
      width: 150,
      render: (val) => dayjs(val).format("DD/MM/YYYY HH:mm")
    },
    {
      title: "Status",
      dataIndex: "status",
      width: 130,
      render: (val) => {
        const s = STATUS_MAP[val] || STATUS_MAP[0];
        return <Tag color={s.color}>{s.text}</Tag>;
      },
    },
    {
      title: "Actions",
      width: 130,
      render: (_, r) => (
          <Button
              type="primary"
              ghost
              icon={<MessageOutlined />}
              size="small"
              onClick={() => openReply(r)}
          >
            {r.status === 2 ? "View" : "Reply"}
          </Button>
      ),
    },
  ];

  return (
      <main className="admin-main">
        <div className="page-heading">
          <div>
            <span className="page-kicker">CUSTOMER SUPPORT</span>
            <h1>User Queries</h1>
            <p>View and respond to inquiries from website users</p>
          </div>
        </div>

        {/* Toolbar: Search, Filter, Reload */}
        <Space style={{ marginBottom: 16, width: "100%", justifyContent: "space-between", flexWrap: "wrap" }}>
          <Space wrap>
            <Input.Search
                placeholder="Search by topic, sender, email..."
                allowClear
                enterButton={<SearchOutlined />}
                style={{ width: 300 }}
                onChange={(e) => setSearchText(e.target.value)}
            />
            <Select
                defaultValue="all"
                style={{ width: 220 }}
                onChange={(val) => setTopicFilter(val)}
            >
              <Select.Option value="all">All Topics</Select.Option>
              <Select.Option value="Heritage Site Information">Heritage Site Information</Select.Option>
              <Select.Option value="Historical & Architectural Details">Historical &amp; Architectural Details</Select.Option>
              <Select.Option value="Upcoming Events & Programmes">Upcoming Events &amp; Programmes</Select.Option>
              <Select.Option value="Event Registration & Eligibility">Event Registration &amp; Eligibility</Select.Option>
              <Select.Option value="Visiting & Accessibility">Visiting &amp; Accessibility</Select.Option>
            </Select>
            <Select
                defaultValue="all"
                style={{ width: 160 }}
                onChange={(val) => setStatusFilter(val)}
            >
              <Select.Option value="all">All Statuses</Select.Option>
              <Select.Option value="0">Pending</Select.Option>
              <Select.Option value="1">In Progress</Select.Option>
              <Select.Option value="2">Replied</Select.Option>
              <Select.Option value="3">Closed</Select.Option>
            </Select>
          </Space>

          <Button icon={<ReloadOutlined />} onClick={load}>Reload</Button>
        </Space>

        <Table rowKey="id" loading={loading} columns={columns} dataSource={filteredData} pagination={{ pageSize: 10 }} scroll={{ x: "max-content" }} />

        <Modal
            title="Details & Reply"
            open={modalOpen}
            onCancel={() => setModalOpen(false)}
            onOk={handleSubmit}
            okText="Send Reply"
            cancelText="Close"
            width={700}
            destroyOnHidden
            okButtonProps={{ style: { display: selectedQuery?.status === 2 ? 'none' : 'block' } }}
        >
          {selectedQuery && (
              <div style={{ marginBottom: 24 }}>
                <Descriptions bordered size="small" column={1}>
                  <Descriptions.Item label="Sender">
                    {selectedQuery.username} ({selectedQuery.email})
                  </Descriptions.Item>
                  <Descriptions.Item label="Subject">
                    <b>{selectedQuery.subject}</b>
                  </Descriptions.Item>
                  <Descriptions.Item label="Query Content">
                    <Paragraph style={{ whiteSpace: 'pre-wrap', marginBottom: 0 }}>
                      {selectedQuery.message}
                    </Paragraph>
                  </Descriptions.Item>
                </Descriptions>
              </div>
          )}

          {selectedQuery?.responses && selectedQuery.responses.length > 0 && (
              <div style={{ marginBottom: 16, background: '#f6ffed', border: '1px solid #b7eb8f', padding: 12, borderRadius: 8 }}>
                <Text strong style={{ color: '#52c41a' }}>Replied:</Text>
                {selectedQuery.responses.map(res => (
                    <div key={res.id} style={{ marginTop: 8 }}>
                      <div style={{ whiteSpace: 'pre-wrap' }}>{res.responseText}</div>
                      <small style={{ color: "#888" }}>By {res.adminName} at {dayjs(res.createdAt).format("DD/MM/YYYY HH:mm")}</small>
                    </div>
                ))}
              </div>
          )}

          {selectedQuery?.status !== 2 && (
              <Form form={form} layout="vertical">
                <Form.Item
                    name="responseText"
                    label="Reply Content"
                    rules={[{ required: true, message: "Please enter a reply" }]}
                >
                  <Input.TextArea rows={4} placeholder="Enter your reply to the user..." />
                </Form.Item>
              </Form>
          )}
        </Modal>
      </main>
  );
}

export default QueriesPage;