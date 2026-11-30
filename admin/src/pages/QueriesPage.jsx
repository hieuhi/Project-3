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
  0: { color: "orange", text: "Chờ xử lý" },
  1: { color: "blue", text: "Đang xử lý" },
  2: { color: "green", text: "Đã trả lời" },
  3: { color: "default", text: "Đã đóng" },
};

function QueriesPage() {
  const [data, setData] = useState([]);
  const [loading, setLoading] = useState(false);
  const [modalOpen, setModalOpen] = useState(false);
  const [selectedQuery, setSelectedQuery] = useState(null);
  const [form] = Form.useForm();

  // State cho Tìm kiếm và Lọc
  const [searchText, setSearchText] = useState("");
  const [statusFilter, setStatusFilter] = useState("all");

  async function load() {
    setLoading(true);
    try {
      const res = await getAll();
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

  useEffect(() => {
    if (modalOpen && selectedQuery) {
      form.resetFields();
    }
  }, [modalOpen, selectedQuery, form]);

  // Logic Tìm kiếm & Lọc
  const filteredData = useMemo(() => {
    return data.filter((item) => {
      // 1. Lọc theo trạng thái (ép kiểu về string để so sánh với value của Select)
      if (statusFilter !== "all" && String(item.status) !== statusFilter) return false;

      // 2. Tìm kiếm theo từ khóa (Người gửi, Email, Tiêu đề)
      if (searchText) {
        const lowerSearch = searchText.toLowerCase();
        const matchUsername = (item.username || "").toLowerCase().includes(lowerSearch);
        const matchEmail = (item.email || "").toLowerCase().includes(lowerSearch);
        const matchSubject = (item.subject || "").toLowerCase().includes(lowerSearch);

        if (!matchUsername && !matchEmail && !matchSubject) return false;
      }

      return true;
    });
  }, [data, searchText, statusFilter]);

  function openReply(record) {
    setSelectedQuery(record);
    setModalOpen(true);
  }

  async function handleSubmit() {
    try {
      const values = await form.validateFields();
      await reply(selectedQuery.id, { responseText: values.responseText });
      message.success("Đã gửi phản hồi thành công");
      setModalOpen(false);
      load();
    } catch (err) {
      if (err?.errorFields) return;
      message.error(err.message || "Lưu thất bại");
    }
  }

  const columns = [
    { title: "ID", dataIndex: "id", width: 60 },
    {
      title: "Người gửi",
      render: (_, r) => (
          <div>
            <b>{r.username}</b><br />
            <small style={{ color: "#888" }}>{r.email}</small>
          </div>
      )
    },
    { title: "Tiêu đề", dataIndex: "subject" },
    {
      title: "Ngày gửi",
      dataIndex: "createdAt",
      width: 150,
      render: (val) => dayjs(val).format("DD/MM/YYYY HH:mm")
    },
    {
      title: "Trạng thái",
      dataIndex: "status",
      width: 130,
      render: (val) => {
        const s = STATUS_MAP[val] || STATUS_MAP[0];
        return <Tag color={s.color}>{s.text}</Tag>;
      },
    },
    {
      title: "Hành động",
      width: 130,
      render: (_, r) => (
          <Button
              type="primary"
              ghost
              icon={<MessageOutlined />}
              size="small"
              onClick={() => openReply(r)}
          >
            {r.status === 2 ? "Xem lại" : "Trả lời"}
          </Button>
      ),
    },
  ];

  return (
      <main className="admin-main">
        <div className="page-heading">
          <div>
            <span className="page-kicker">HỖ TRỢ KHÁCH HÀNG</span>
            <h1>Câu hỏi của Người dùng</h1>
            <p>Xem và phản hồi các thắc mắc từ người dùng trên website</p>
          </div>
        </div>

        {/* Thanh công cụ: Tìm kiếm, Lọc, Tải lại */}
        <Space style={{ marginBottom: 16, width: "100%", justifyContent: "space-between", flexWrap: "wrap" }}>
          <Space wrap>
            <Input.Search
                placeholder="Tìm theo tiêu đề, người gửi, email..."
                allowClear
                enterButton={<SearchOutlined />}
                style={{ width: 300 }}
                onChange={(e) => setSearchText(e.target.value)}
            />
            <Select
                defaultValue="all"
                style={{ width: 160 }}
                onChange={(val) => setStatusFilter(val)}
            >
              <Select.Option value="all">Tất cả trạng thái</Select.Option>
              <Select.Option value="0">Chờ xử lý</Select.Option>
              <Select.Option value="1">Đang xử lý</Select.Option>
              <Select.Option value="2">Đã trả lời</Select.Option>
              <Select.Option value="3">Đã đóng</Select.Option>
            </Select>
          </Space>

          <Button icon={<ReloadOutlined />} onClick={load}>Tải lại</Button>
        </Space>

        <Table rowKey="id" loading={loading} columns={columns} dataSource={filteredData} pagination={{ pageSize: 10 }} />

        <Modal
            title="Chi tiết & Phản hồi"
            open={modalOpen}
            onCancel={() => setModalOpen(false)}
            onOk={handleSubmit}
            okText="Gửi phản hồi"
            cancelText="Đóng"
            width={700}
            destroyOnHidden
            okButtonProps={{ style: { display: selectedQuery?.status === 2 ? 'none' : 'block' } }}
        >
          {selectedQuery && (
              <div style={{ marginBottom: 24 }}>
                <Descriptions bordered size="small" column={1}>
                  <Descriptions.Item label="Người gửi">
                    {selectedQuery.username} ({selectedQuery.email})
                  </Descriptions.Item>
                  <Descriptions.Item label="Tiêu đề">
                    <b>{selectedQuery.subject}</b>
                  </Descriptions.Item>
                  <Descriptions.Item label="Nội dung câu hỏi">
                    <Paragraph style={{ whiteSpace: 'pre-wrap', marginBottom: 0 }}>
                      {selectedQuery.message}
                    </Paragraph>
                  </Descriptions.Item>
                </Descriptions>
              </div>
          )}

          {selectedQuery?.responses && selectedQuery.responses.length > 0 && (
              <div style={{ marginBottom: 16, background: '#f6ffed', border: '1px solid #b7eb8f', padding: 12, borderRadius: 8 }}>
                <Text strong style={{ color: '#52c41a' }}>Đã phản hồi:</Text>
                {selectedQuery.responses.map(res => (
                    <div key={res.id} style={{ marginTop: 8 }}>
                      <div style={{ whiteSpace: 'pre-wrap' }}>{res.responseText}</div>
                      <small style={{ color: "#888" }}>Bởi {res.adminName} lúc {dayjs(res.createdAt).format("DD/MM/YYYY HH:mm")}</small>
                    </div>
                ))}
              </div>
          )}

          {selectedQuery?.status !== 2 && (
              <Form form={form} layout="vertical">
                <Form.Item
                    name="responseText"
                    label="Nội dung phản hồi"
                    rules={[{ required: true, message: "Vui lòng nhập nội dung phản hồi" }]}
                >
                  <Input.TextArea rows={4} placeholder="Nhập câu trả lời cho người dùng..." />
                </Form.Item>
              </Form>
          )}
        </Modal>
      </main>
  );
}

export default QueriesPage;