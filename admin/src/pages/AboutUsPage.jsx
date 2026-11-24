import { useEffect, useState } from "react";
import { Table, Button, Space, Modal, Form, message, Input } from "antd";
import { EditOutlined, ReloadOutlined } from "@ant-design/icons";
import { getAboutUs, updateAboutUs } from "../services/contentService";

function AboutUsPage() {
  const [data, setData] = useState([]);
  const [loading, setLoading] = useState(false);
  const [modalOpen, setModalOpen] = useState(false);
  const [editing, setEditing] = useState(null);
  const [form] = Form.useForm();

  async function load() {
    setLoading(true);
    try {
      const res = await getAboutUs();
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
    if (modalOpen && editing) {
      form.setFieldsValue({
        title: editing.title,
        bodyHtml: editing.bodyHtml,
      });
    }
  }, [modalOpen, editing, form]);

  function openEdit(record) {
    setEditing(record);
    setModalOpen(true);
  }

  async function handleSubmit() {
    try {
      const values = await form.validateFields();
      await updateAboutUs(editing.id, values);
      message.success("Đã cập nhật nội dung About Us");
      setModalOpen(false);
      load();
    } catch (err) {
      if (err?.errorFields) return;
      message.error(err.message || "Lưu thất bại");
    }
  }

  // Hàm loại bỏ thẻ HTML để hiển thị an toàn trên Bảng
  const stripHtml = (html) => {
    if (!html) return "";
    return html.replace(/<[^>]*>?/gm, '');
  };

  const columns = [
    { title: "Thứ tự", dataIndex: "displayOrder", width: 80 },
    { title: "Mã định danh (Key)", dataIndex: "key", width: 200 },
    { title: "Tiêu đề", dataIndex: "title", width: 250, ellipsis: true },
    { 
      title: "Nội dung (Text)", 
      dataIndex: "bodyHtml", 
      ellipsis: true,
      render: (text) => stripHtml(text)
    },
    {
      title: "Hành động",
      width: 100,
      render: (_, r) => (
        <Button icon={<EditOutlined />} size="small" type="primary" ghost onClick={() => openEdit(r)}>
          Sửa
        </Button>
      ),
    },
  ];

  return (
    <main className="admin-main">
      <div className="page-heading">
        <div>
          <span className="page-kicker">QUẢN LÝ NỘI DUNG</span>
          <h1>Trang About Us</h1>
          <p>Chỉnh sửa các mục giới thiệu (Sứ mệnh, Đội ngũ, Thành tựu...)</p>
        </div>
      </div>

      <Space style={{ marginBottom: 16 }}>
        <Button icon={<ReloadOutlined />} onClick={load}>Tải lại</Button>
      </Space>

      <Table rowKey="id" loading={loading} columns={columns} dataSource={data} pagination={false} />

      <Modal
        title={`Sửa: ${editing?.title}`}
        open={modalOpen}
        onCancel={() => setModalOpen(false)}
        onOk={handleSubmit}
        okText="Lưu"
        cancelText="Hủy"
        width={700}
        destroyOnHidden
      >
        <Form form={form} layout="vertical">
          <Form.Item name="title" label="Tiêu đề" rules={[{ required: true, message: "Nhập tiêu đề" }]}>
            <Input />
          </Form.Item>
          <Form.Item name="bodyHtml" label="Nội dung (HTML cho phép)" rules={[{ required: true, message: "Nhập nội dung" }]}>
            <Input.TextArea rows={8} placeholder="<p>Nội dung...</p>" />
          </Form.Item>
        </Form>
      </Modal>
    </main>
  );
}

export default AboutUsPage;