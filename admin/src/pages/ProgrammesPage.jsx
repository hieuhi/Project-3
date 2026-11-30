import { useEffect, useState, useMemo } from "react";
import {
  Table, Button, Input, Space, Modal, Form, message,
  Popconfirm, Tag, Switch, DatePicker, Select, Upload, Image, InputNumber
} from "antd";
import {
  PlusOutlined, EditOutlined, DeleteOutlined, ReloadOutlined,
  UploadOutlined, SearchOutlined
} from "@ant-design/icons";
import dayjs from "dayjs";
import { getAll, create, update, remove, uploadFile } from "../services/programmeService";

const PROGRAMME_TYPES = [
  { value: 0, label: "Awareness (Nhận thức)" },
  { value: 1, label: "Cultural (Văn hóa)" },
  { value: 2, label: "Exhibition (Triển lãm)" },
  { value: 3, label: "Heritage Walk (Đi bộ di sản)" },
  { value: 4, label: "Other (Khác)" },
];

function ProgrammesPage() {
  const [data, setData] = useState([]);
  const [loading, setLoading] = useState(false);
  const [modalOpen, setModalOpen] = useState(false);
  const [editing, setEditing] = useState(null);
  const [form] = Form.useForm();
  const [uploading, setUploading] = useState(false);

  // State cho Tìm kiếm & Lọc
  const [searchText, setSearchText] = useState("");
  const [typeFilter, setTypeFilter] = useState("all");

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
    if (modalOpen && editing) {
      form.setFieldsValue({
        title: editing.title,
        shortDescription: editing.shortDescription,
        fullDescription: editing.fullDescription,
        programmeType: editing.programmeType,
        location: editing.location,
        startDate: editing.startDate ? dayjs(editing.startDate) : null,
        endDate: editing.endDate ? dayjs(editing.endDate) : null,
        coverImageUrl: editing.coverImageUrl,
        isActive: editing.isActive,
        minAge: editing.minAge,
        maxParticipants: editing.maxParticipants,
        isFree: editing.isFree,
      });
    }
  }, [modalOpen, editing, form]);

  // Logic Tìm kiếm & Lọc
  const filteredData = useMemo(() => {
    return data.filter((item) => {
      // 1. Lọc theo loại
      if (typeFilter !== "all" && String(item.programmeType) !== typeFilter) return false;

      // 2. Tìm kiếm theo từ khóa
      if (searchText) {
        const lowerSearch = searchText.toLowerCase();
        const matchTitle = (item.title || "").toLowerCase().includes(lowerSearch);
        const matchLocation = (item.location || "").toLowerCase().includes(lowerSearch);

        if (!matchTitle && !matchLocation) return false;
      }

      return true;
    });
  }, [data, searchText, typeFilter]);

  function openCreate() {
    setEditing(null);
    form.resetFields();
    form.setFieldsValue({ programmeType: 0, isActive: true });
    setModalOpen(true);
  }

  function openEdit(record) {
    setEditing(record);
    setModalOpen(true);
  }

  async function handleSubmit() {
    try {
      const values = await form.validateFields();

      const payload = {
        ...values,
        startDate: values.startDate ? values.startDate.toISOString() : null,
        endDate: values.endDate ? values.endDate.toISOString() : null,
      };

      if (editing) {
        await update(editing.id, payload);
        message.success("Đã cập nhật chương trình");
      } else {
        await create(payload);
        message.success("Đã tạo chương trình mới");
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
      message.success("Đã xóa chương trình");
      load();
    } catch (err) {
      message.error(err.message || "Xóa thất bại");
    }
  }

  async function handleUploadCover(file) {
    setUploading(true);
    try {
      const res = await uploadFile(file);
      form.setFieldsValue({ coverImageUrl: res.url });
      message.success("Tải ảnh bìa thành công");
    } catch (err) {
      message.error(err.message || "Upload thất bại");
    } finally {
      setUploading(false);
    }
    return false;
  }

  const columns = [
    { title: "ID", dataIndex: "id", width: 60 },
    { title: "Tiêu đề", dataIndex: "title" },
    {
      title: "Loại",
      dataIndex: "programmeType",
      width: 160,
      render: (val) => {
        const type = PROGRAMME_TYPES.find(t => t.value === val);
        return <Tag color="blue">{type ? type.label : val}</Tag>;
      }
    },
    {
      title: "Thời gian",
      width: 200,
      render: (_, r) => {
        const start = dayjs(r.startDate).format("DD/MM/YYYY");
        const end = r.endDate ? dayjs(r.endDate).format("DD/MM/YYYY") : "";
        return end ? `${start} - ${end}` : start;
      }
    },
        { title: "Địa điểm", dataIndex: "location" },
    { title: "Giá vé", dataIndex: "isFree", width: 100, render: (v) => (v ? <Tag color="green">Miễn phí</Tag> : <Tag color="red">Có phí</Tag>) },
    { title: "Độ tuổi", dataIndex: "minAge", width: 90, render: (v) => (v ? `+` : "Mọi lứa tuổi") },
    { title: "Giới hạn", dataIndex: "maxParticipants", width: 90, render: (v) => (v ? ` người` : "Không giới hạn") },
    {
      title: "Trạng thái",
      dataIndex: "isActive",
      width: 120,
      render: (v) => (v ? <Tag color="green">Hoạt động</Tag> : <Tag color="red">Đã ẩn</Tag>),
    },
    {
      title: "Hành động",
      width: 180,
      render: (_, r) => (
          <Space>
            <Button icon={<EditOutlined />} size="small" onClick={() => openEdit(r)}>Sửa</Button>
            <Popconfirm title="Xóa chương trình này?" onConfirm={() => handleDelete(r.id)} okText="Xóa" cancelText="Hủy">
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
            <span className="page-kicker">QUẢN LÝ SỰ KIỆN</span>
            <h1>Chương trình & Sự kiện</h1>
            <p>Quản lý các hoạt động, triển lãm, lễ hội văn hóa</p>
          </div>
        </div>

        {/* Thanh công cụ: Tìm kiếm, Lọc, Tải lại */}
        <Space style={{ marginBottom: 16, width: "100%", justifyContent: "space-between", flexWrap: "wrap" }}>
          <Space wrap>
            <Input.Search
                placeholder="Tìm theo tiêu đề, địa điểm..."
                allowClear
                enterButton={<SearchOutlined />}
                style={{ width: 280 }}
                onChange={(e) => setSearchText(e.target.value)}
            />
            <Select
                defaultValue="all"
                style={{ width: 200 }}
                onChange={(val) => setTypeFilter(val)}
            >
              <Select.Option value="all">Tất cả loại</Select.Option>
              {PROGRAMME_TYPES.map(type => (
                  <Select.Option key={type.value} value={String(type.value)}>{type.label}</Select.Option>
              ))}
            </Select>
          </Space>

          <Space>
            <Button icon={<ReloadOutlined />} onClick={load}>Tải lại</Button>
            <Button type="primary" icon={<PlusOutlined />} onClick={openCreate}>Thêm Chương trình</Button>
          </Space>
        </Space>

        <Table rowKey="id" loading={loading} columns={columns} dataSource={filteredData} pagination={{ pageSize: 10 }} />

        <Modal
            title={editing ? "Sửa Chương trình" : "Thêm Chương trình mới"}
            open={modalOpen}
            onCancel={() => setModalOpen(false)}
            onOk={handleSubmit}
            okText="Lưu"
            cancelText="Hủy"
            width={800}
            destroyOnHidden
        >
          <Form form={form} layout="vertical">
            <Form.Item name="title" label="Tiêu đề chương trình" rules={[{ required: true, message: "Nhập tiêu đề" }]}>
              <Input />
            </Form.Item>

            {!editing && (
                <Form.Item name="slug" label="Slug (chữ thường a-z, số, dấu -)" rules={[
                  { required: true, message: "Nhập slug" },
                  { pattern: /^[a-z0-9-]+$/, message: "Chỉ a-z, 0-9, dấu -" }
                ]}>
                  <Input placeholder="VD: le-hoi-den-hung" />
                </Form.Item>
            )}

            <Form.Item name="programmeType" label="Loại chương trình" rules={[{ required: true }]}>
              <Select options={PROGRAMME_TYPES} />
            </Form.Item>

            <Space style={{ display: 'flex', gap: 16 }}>
              <Form.Item name="startDate" label="Ngày bắt đầu" rules={[{ required: true, message: "Chọn ngày" }]}>
                <DatePicker format="DD/MM/YYYY" style={{ width: '100%' }} />
              </Form.Item>
              <Form.Item name="endDate" label="Ngày kết thúc">
                <DatePicker format="DD/MM/YYYY" style={{ width: '100%' }} />
              </Form.Item>
            </Space>

                      <Form.Item name="location" label="Địa điểm tổ chức">
            <Input />
          </Form.Item>

          <Space style={{ display: 'flex', gap: 16, marginBottom: 16 }}>
            <Form.Item name="minAge" label="Độ tuổi tối thiểu" style={{ marginBottom: 0 }}>
              <InputNumber min={0} placeholder="VD: 18" style={{ width: 150 }} />
            </Form.Item>
            <Form.Item name="maxParticipants" label="Giới hạn người" style={{ marginBottom: 0 }}>
              <InputNumber min={1} placeholder="VD: 50" style={{ width: 150 }} />
            </Form.Item>
            <Form.Item name="isFree" label="Miễn phí tham gia" valuePropName="checked" style={{ marginBottom: 0 }}>
              <Switch />
            </Form.Item>
          </Space>

            <Form.Item name="shortDescription" label="Mô tả ngắn">
              <Input.TextArea rows={2} maxLength={500} showCount />
            </Form.Item>

            <Form.Item name="fullDescription" label="Mô tả chi tiết (HTML cho phép)" rules={[{ required: true, message: "Nhập nội dung" }]}>
              <Input.TextArea rows={5} placeholder="<p>Nội dung...</p>" />
            </Form.Item>

            <Form.Item label="Ảnh bìa (Cover Image)">
              <Space>
                <Form.Item name="coverImageUrl" noStyle>
                  <Input placeholder="Nhập URL hoặc tải ảnh lên" style={{ width: 400 }} />
                </Form.Item>
                <Upload accept="image/*" showUploadList={false} beforeUpload={handleUploadCover} disabled={uploading}>
                  <Button icon={<UploadOutlined />} loading={uploading}>Tải lên</Button>
                </Upload>
              </Space>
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

export default ProgrammesPage;
