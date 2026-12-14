import { useEffect, useState } from "react";
import {
  Table, Button, Input, Space, Modal, Form, message,
  Popconfirm, Tag, Switch, InputNumber
} from "antd";
import {
  PlusOutlined, EditOutlined, DeleteOutlined, ReloadOutlined
} from "@ant-design/icons";
import {
  getActive, create, update, remove
} from "../services/categoryService";

function CategoriesPage() {
  const [data, setData] = useState([]);
  const [loading, setLoading] = useState(false);
  const [modalOpen, setModalOpen] = useState(false);
  const [editing, setEditing] = useState(null);
  const [form] = Form.useForm();

  async function load() {
    setLoading(true);
    try {
      const res = await getActive();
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

  function openCreate() {
    setEditing(null);
    form.resetFields();
    form.setFieldsValue({ displayOrder: 0, isActive: true });
    setModalOpen(true);
  }

  useEffect(() => {
    if (modalOpen && editing) {
      form.setFieldsValue({
        name: editing.name,
        description: editing.description,
        displayOrder: editing.displayOrder,
        isActive: editing.isActive,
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
      if (editing) {
        await update(editing.id, values);
        message.success("Category updated");
      } else {
        await create(values);
        message.success("Category created");
      }
      setModalOpen(false);
      load();
    } catch (err) {
      if (err?.errorFields) return;
      message.error(err.message || "Failed to save");
    }
  }

  async function handleDelete(id) {
    try {
      await remove(id);
      message.success("Category deleted (hidden)");
      load();
    } catch (err) {
      message.error(err.message || "Failed to delete");
    }
  }

  const columns = [
    { title: "ID", dataIndex: "id", width: 60 },
    { title: "Category Name", dataIndex: "name" },
    { title: "Slug", dataIndex: "slug" },
    { title: "Description", dataIndex: "description", ellipsis: true },
    { title: "Order", dataIndex: "displayOrder", width: 80 },
    {
      title: "Status",
      dataIndex: "isActive",
      width: 120,
      render: (v) => (v ? <Tag color="green">Active</Tag> : <Tag color="red">Hidden</Tag>),
    },
    {
      title: "Actions",
      width: 170,
      render: (_, r) => (
        <Space>
          <Button icon={<EditOutlined />} size="small" onClick={() => openEdit(r)}>Edit</Button>
          <Popconfirm title="Delete this category?" onConfirm={() => handleDelete(r.id)} okText="Delete" cancelText="Cancel">
            <Button icon={<DeleteOutlined />} size="small" danger>Delete</Button>
          </Popconfirm>
        </Space>
      ),
    },
  ];

  return (
    <main className="admin-main">
      <div className="page-heading">
        <div>
          <span className="page-kicker">CONTENT MANAGEMENT</span>
          <h1>Heritage Categories</h1>
          <p>Manage heritage types (Fortresses, Palaces, Museums...)</p>
        </div>
      </div>

      <Space style={{ marginBottom: 16 }} wrap>
        <Button icon={<ReloadOutlined />} onClick={load}>Reload</Button>
        <Button type="primary" icon={<PlusOutlined />} onClick={openCreate}>Add Category</Button>
      </Space>

      <Table rowKey="id" loading={loading} columns={columns} dataSource={data} pagination={false} scroll={{ x: "max-content" }} />

      <Modal
        title={editing ? "Edit Category" : "Add Category"}
        open={modalOpen}
        onCancel={() => setModalOpen(false)}
        onOk={handleSubmit}
        okText="Save"
        cancelText="Cancel"
        destroyOnHidden
      >
        <Form form={form} layout="vertical">
          <Form.Item name="name" label="Category Name" rules={[{ required: true, message: "Enter name" }]}>
            <Input />
          </Form.Item>

          {!editing && (
            <Form.Item name="slug" label="Slug (lowercase a-z, numbers, -)" rules={[
              { required: true, message: "Enter slug" },
              { pattern: /^[a-z0-9-]+$/, message: "Only a-z, 0-9, and - allowed" }
            ]}>
              <Input placeholder="e.g., fortresses" />
            </Form.Item>
          )}

          <Form.Item name="description" label="Description">
            <Input.TextArea rows={3} maxLength={500} showCount />
          </Form.Item>

          <Form.Item name="displayOrder" label="Display Order">
            <InputNumber min={0} />
          </Form.Item>

          {editing && (
            <Form.Item name="isActive" label="Active" valuePropName="checked">
              <Switch />
            </Form.Item>
          )}
        </Form>
      </Modal>
    </main>
  );
}

export default CategoriesPage;