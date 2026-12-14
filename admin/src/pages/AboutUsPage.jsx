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
      message.error(err.message || "Failed to load data");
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
      message.success("About Us content updated");
      setModalOpen(false);
      load();
    } catch (err) {
      if (err?.errorFields) return;
      message.error(err.message || "Failed to save");
    }
  }

  // Strip HTML tags for safe display in the table
  const stripHtml = (html) => {
    if (!html) return "";
    return html.replace(/<[^>]*>?/gm, '');
  };

  const columns = [
    { title: "Order", dataIndex: "displayOrder", width: 80 },
    { title: "Identifier (Key)", dataIndex: "key", width: 200 },
    { title: "Title", dataIndex: "title", width: 250, ellipsis: true },
    { 
      title: "Content (Text)", 
      dataIndex: "bodyHtml", 
      ellipsis: true,
      render: (text) => stripHtml(text)
    },
    {
      title: "Actions",
      width: 100,
      render: (_, r) => (
        <Button icon={<EditOutlined />} size="small" type="primary" ghost onClick={() => openEdit(r)}>
          Edit
        </Button>
      ),
    },
  ];

  return (
    <main className="admin-main">
      <div className="page-heading">
        <div>
          <span className="page-kicker">CONTENT MANAGEMENT</span>
          <h1>About Us Page</h1>
          <p>Edit introduction sections (Mission, Team, Achievements...)</p>
        </div>
      </div>

      <Space style={{ marginBottom: 16 }}>
        <Button icon={<ReloadOutlined />} onClick={load}>Reload</Button>
      </Space>

      <Table rowKey="id" loading={loading} columns={columns} dataSource={data} pagination={false} scroll={{ x: "max-content" }} />

      <Modal
        title={`Edit: ${editing?.title}`}
        open={modalOpen}
        onCancel={() => setModalOpen(false)}
        onOk={handleSubmit}
        okText="Save"
        cancelText="Cancel"
        width={700}
        destroyOnHidden
      >
        <Form form={form} layout="vertical">
          <Form.Item name="title" label="Title" rules={[{ required: true, message: "Enter title" }]}>
            <Input />
          </Form.Item>
          <Form.Item name="bodyHtml" label="Content (HTML allowed)" rules={[{ required: true, message: "Enter content" }]}>
            <Input.TextArea rows={8} placeholder="<p>Content...</p>" />
          </Form.Item>
        </Form>
      </Modal>
    </main>
  );
}

export default AboutUsPage;