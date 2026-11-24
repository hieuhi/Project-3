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
      message.error(err.message || "Tải dữ liệu thất bại");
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
        message.success("Đã cập nhật Danh mục");
      } else {
        await create(values);
        message.success("Đã tạo Danh mục");
      }
      setModalOpen(false);
      load();
    } catch (err) {
      if (err?.errorFields) return;
      message.error(err.message || "Lưu thất bại");
    }
  }

  async function handleDelete(id) {
    try {
      await remove(id);
      message.success("Đã xóa (tạm ẩn) Danh mục");
      load();
    } catch (err) {
      message.error(err.message || "Xóa thất bại");
    }
  }

  const columns = [
    { title: "ID", dataIndex: "id", width: 60 },
    { title: "Tên danh mục", dataIndex: "name" },
    { title: "Slug", dataIndex: "slug" },
    { title: "Mô tả", dataIndex: "description", ellipsis: true },
    { title: "Thứ tự", dataIndex: "displayOrder", width: 80 },
    {
      title: "Trạng thái",
      dataIndex: "isActive",
      width: 120,
      render: (v) => (v ? <Tag color="green">Hoạt động</Tag> : <Tag color="red">Đã ẩn</Tag>),
    },
    {
      title: "Hành động",
      width: 170,
      render: (_, r) => (
        <Space>
          <Button icon={<EditOutlined />} size="small" onClick={() => openEdit(r)}>Sửa</Button>
          <Popconfirm title="Xóa Danh mục này?" onConfirm={() => handleDelete(r.id)} okText="Xóa" cancelText="Hủy">
            <Button icon={<DeleteOutlined />} size="small" danger>Xóa</Button>
          </Popconfirm>
        </Space>
      ),
    },
  ];

  return (
    <main className="admin-main">
      <div className="page-heading">
        <div>
          <span className="page-kicker">QUẢN LÝ NỘI DUNG</span>
          <h1>Danh mục Di sản</h1>
          <p>Quản lý các loại hình di sản (Pháo đài, Cung điện, Bảo tàng...)</p>
        </div>
      </div>

      <Space style={{ marginBottom: 16 }} wrap>
        <Button icon={<ReloadOutlined />} onClick={load}>Tải lại</Button>
        <Button type="primary" icon={<PlusOutlined />} onClick={openCreate}>Thêm Danh mục</Button>
      </Space>

      <Table rowKey="id" loading={loading} columns={columns} dataSource={data} pagination={false} />

      <Modal
        title={editing ? "Sửa Danh mục" : "Thêm Danh mục"}
        open={modalOpen}
        onCancel={() => setModalOpen(false)}
        onOk={handleSubmit}
        okText="Lưu"
        cancelText="Hủy"
        destroyOnHidden
      >
        <Form form={form} layout="vertical">
          <Form.Item name="name" label="Tên danh mục" rules={[{ required: true, message: "Nhập tên" }]}>
            <Input />
          </Form.Item>

          {!editing && (
            <Form.Item name="slug" label="Slug (chữ thường a-z, số, dấu -)" rules={[
              { required: true, message: "Nhập slug" },
              { pattern: /^[a-z0-9-]+$/, message: "Chỉ a-z, 0-9, dấu -" }
            ]}>
              <Input placeholder="VD: phao-dai" />
            </Form.Item>
          )}

          <Form.Item name="description" label="Mô tả">
            <Input.TextArea rows={3} maxLength={500} showCount />
          </Form.Item>

          <Form.Item name="displayOrder" label="Thứ tự hiển thị">
            <InputNumber min={0} />
          </Form.Item>

          {editing && (
            <Form.Item name="isActive" label="Đang hoạt động" valuePropName="checked">
              <Switch />
            </Form.Item>
          )}
        </Form>
      </Modal>
    </main>
  );
}

export default CategoriesPage;