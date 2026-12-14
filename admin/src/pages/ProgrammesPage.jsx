import { useEffect, useState, useMemo } from "react";
import {
  Table, Button, Input, Space, Modal, Form, message,
  Popconfirm, Tag, Switch, DatePicker, Select, Upload
} from "antd";
import {
  PlusOutlined, EditOutlined, DeleteOutlined, ReloadOutlined,
  UploadOutlined, SearchOutlined, TeamOutlined, CheckOutlined, CloseOutlined
} from "@ant-design/icons";
import dayjs from "dayjs";
import { getAll, create, update, remove, uploadFile } from "../services/programmeService";
import { getAllInterests, updateInterestStatus } from "../services/interactionService";

const PROGRAMME_TYPES = [
  { value: 0, label: "Awareness" },
  { value: 1, label: "Cultural" },
  { value: 2, label: "Exhibition" },
  { value: 3, label: "Heritage Walk" },
  { value: 4, label: "Other" },
];

const STATUS_MAP = {
  0: { color: "orange", text: "Pending" },
  1: { color: "green", text: "Approved" },
  2: { color: "red", text: "Rejected" },
  3: { color: "default", text: "Cancelled" },
};

function ProgrammesPage() {
  const [data, setData] = useState([]);
  const [loading, setLoading] = useState(false);
  
  const [modalOpen, setModalOpen] = useState(false);
  const [editing, setEditing] = useState(null);
  const [form] = Form.useForm();
  const [uploading, setUploading] = useState(false);

  const [searchText, setSearchText] = useState("");
  const [typeFilter, setTypeFilter] = useState("all");

  const [interestsModalOpen, setInterestsModalOpen] = useState(false);
  const [selectedProgramme, setSelectedProgramme] = useState(null);
  const [interestsData, setInterestsData] = useState([]);
  const [interestsLoading, setInterestsLoading] = useState(false);

  async function load() {
    setLoading(true);
    try {
      const res = await getAll();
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

  const filteredData = useMemo(() => {
    return data.filter((item) => {
      if (typeFilter !== "all" && String(item.programmeType) !== typeFilter) return false;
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
    form.setFieldsValue({ programmeType: 0, isActive: true, isFree: true });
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
        message.success("Programme updated");
      } else {
        await create(payload);
        message.success("New programme created");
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
      message.success("Programme deleted");
      load();
    } catch (err) {
      message.error(err.message || "Failed to delete");
    }
  }

  async function handleUploadCover(file) {
    setUploading(true);
    try {
      const res = await uploadFile(file);
      form.setFieldsValue({ coverImageUrl: res.url });
      message.success("Cover image uploaded successfully");
    } catch (err) {
      message.error(err.message || "Upload failed");
    } finally {
      setUploading(false);
    }
    return false;
  }

  async function openInterestsModal(record) {
    setSelectedProgramme(record);
    setInterestsModalOpen(true);
    setInterestsLoading(true);
    try {
      const res = await getAllInterests();
      const filtered = (res || []).filter(i => i.programmeId === record.id);
      setInterestsData(filtered);
    } catch (err) {
      message.error("Failed to load registrations");
    } finally {
      setInterestsLoading(false);
    }
  }

  async function handleUpdateStatus(id, status) {
    try {
      await updateInterestStatus(id, status);
      message.success("Status updated");
      const res = await getAllInterests();
      const filtered = (res || []).filter(i => i.programmeId === selectedProgramme.id);
      setInterestsData(filtered);
    } catch (err) {
      message.error(err.message || "Failed to update");
    }
  }

  const columns = [
    { title: "ID", dataIndex: "id", width: 60 },
    { title: "Title", dataIndex: "title" },
    {
      title: "Type", dataIndex: "programmeType", width: 160,
      render: (val) => {
        const type = PROGRAMME_TYPES.find(t => t.value === val);
        return <Tag color="blue">{type ? type.label : val}</Tag>;
      }
    },
    {
      title: "Schedule", width: 200,
      render: (_, r) => {
        const start = dayjs(r.startDate).format("DD/MM/YYYY");
        const end = r.endDate ? dayjs(r.endDate).format("DD/MM/YYYY") : "";
        return end ? `${start} - ${end}` : start;
      }
    },
    { title: "Location", dataIndex: "location" },
    { title: "Ticket", dataIndex: "isFree", width: 100, render: (v) => (v ? <Tag color="green">Free</Tag> : <Tag color="red">Paid</Tag>) },
    { title: "Min Age", dataIndex: "minAge", width: 90, render: (v) => (v ? `${v}+` : "All ages") },
    { title: "Capacity", dataIndex: "maxParticipants", width: 90, render: (v) => (v ? `${v} people` : "Unlimited") },
    { title: "Status", dataIndex: "isActive", width: 120, render: (v) => (v ? <Tag color="green">Active</Tag> : <Tag color="red">Hidden</Tag>) },
    {
      title: "Actions", width: 280,
      render: (_, r) => (
        <Space>
          <Button icon={<TeamOutlined />} size="small" onClick={() => openInterestsModal(r)}>Registrations</Button>
          <Button icon={<EditOutlined />} size="small" onClick={() => openEdit(r)}>Edit</Button>
          <Popconfirm title="Delete this programme?" onConfirm={() => handleDelete(r.id)} okText="Delete" cancelText="Cancel">
            <Button icon={<DeleteOutlined />} size="small" danger>Delete</Button>
          </Popconfirm>
        </Space>
      ),
    },
  ];

  const interestColumns = [
    { title: "ID", dataIndex: "id", width: 60 },
    {
      title: "Registrant",
      render: (_, r) => (
        <div>
          <b>{r.username}</b><br />
          <small style={{ color: "#888" }}>{r.email}</small>
        </div>
      )
    },
    { title: "Phone", dataIndex: "phoneNumber" },
    { title: "Message", dataIndex: "message", ellipsis: true },
    {
      title: "Reg. Date", dataIndex: "createdAt", width: 120,
      render: (val) => dayjs(val).format("DD/MM/YYYY")
    },
    {
      title: "Status", dataIndex: "status", width: 120,
      render: (val) => {
        const s = STATUS_MAP[val] || STATUS_MAP[0];
        return <Tag color={s.color}>{s.text}</Tag>;
      },
    },
    {
      title: "Review", width: 150,
      render: (_, r) => (
        <Space>
          {r.status === 0 && (
            <>
              <Popconfirm title="Approve?" onConfirm={() => handleUpdateStatus(r.id, 1)}>
                <Button type="primary" size="small" icon={<CheckOutlined />} />
              </Popconfirm>
              <Popconfirm title="Reject?" onConfirm={() => handleUpdateStatus(r.id, 2)}>
                <Button danger size="small" icon={<CloseOutlined />} />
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
          <h1>Programmes & Events</h1>
          <p>Manage activities and participant lists</p>
        </div>
      </div>

      <Space style={{ marginBottom: 16, width: "100%", justifyContent: "space-between", flexWrap: "wrap" }}>
        <Space wrap>
          <Input.Search 
            placeholder="Search by title, location..." 
            allowClear enterButton={<SearchOutlined />} style={{ width: 280 }}
            onChange={(e) => setSearchText(e.target.value)}
          />
          <Select defaultValue="all" style={{ width: 200 }} onChange={(val) => setTypeFilter(val)}>
            <Select.Option value="all">All Types</Select.Option>
            {PROGRAMME_TYPES.map(type => (
              <Select.Option key={type.value} value={String(type.value)}>{type.label}</Select.Option>
            ))}
          </Select>
        </Space>
        <Space>
          <Button icon={<ReloadOutlined />} onClick={load}>Reload</Button>
          <Button type="primary" icon={<PlusOutlined />} onClick={openCreate}>Add Programme</Button>
        </Space>
      </Space>

      <Table rowKey="id" loading={loading} columns={columns} dataSource={filteredData} pagination={{ pageSize: 10 }} scroll={{ x: 1000 }} />

      <Modal
        title={editing ? "Edit Programme" : "Add New Programme"}
        open={modalOpen} onCancel={() => setModalOpen(false)} onOk={handleSubmit}
        okText="Save" cancelText="Cancel" width={800} destroyOnHidden
      >
        <Form form={form} layout="vertical">
          <Form.Item name="title" label="Programme Title" rules={[{ required: true, message: "Enter title" }]}>
            <Input />
          </Form.Item>
          {!editing && (
            <Form.Item name="slug" label="Slug" rules={[{ required: true, message: "Enter slug" }]}>
              <Input placeholder="e.g., hung-kings-festival" />
            </Form.Item>
          )}
          <Form.Item name="programmeType" label="Programme Type" rules={[{ required: true }]}>
            <Select options={PROGRAMME_TYPES} />
          </Form.Item>
          <Space style={{ display: 'flex', gap: 16 }}>
            <Form.Item name="startDate" label="Start Date" rules={[{ required: true }]}>
              <DatePicker format="DD/MM/YYYY" />
            </Form.Item>
            <Form.Item name="endDate" label="End Date">
              <DatePicker format="DD/MM/YYYY" />
            </Form.Item>
          </Space>
          <Form.Item name="location" label="Venue / Location"><Input /></Form.Item>

          <Space style={{ display: 'flex', gap: 16, marginBottom: 16 }}>
            <Form.Item name="minAge" label="Minimum Age" style={{ marginBottom: 0 }}>
              <Input type="number" placeholder="e.g., 18" style={{ width: 150 }} />
            </Form.Item>
            <Form.Item name="maxParticipants" label="Max Participants" style={{ marginBottom: 0 }}>
              <Input type="number" placeholder="e.g., 50" style={{ width: 150 }} />
            </Form.Item>
            <Form.Item name="isFree" label="Free Admission" valuePropName="checked" style={{ marginBottom: 0 }}>
              <Switch />
            </Form.Item>
          </Space>

          <Form.Item name="shortDescription" label="Short Description"><Input.TextArea rows={2} maxLength={500} showCount /></Form.Item>
          <Form.Item name="fullDescription" label="Full Description" rules={[{ required: true }]}><Input.TextArea rows={5} /></Form.Item>
          <Form.Item label="Cover Image">
            <Space>
              <Form.Item name="coverImageUrl" noStyle><Input placeholder="Enter URL or upload" style={{ width: 400 }} /></Form.Item>
              <Upload accept="image/*" showUploadList={false} beforeUpload={handleUploadCover} disabled={uploading}>
                <Button icon={<UploadOutlined />} loading={uploading}>Upload</Button>
              </Upload>
            </Space>
          </Form.Item>
          {editing && (
            <Form.Item name="isActive" label="Active" valuePropName="checked"><Switch /></Form.Item>
          )}
        </Form>
      </Modal>

      <Modal
        title={`Registrations: ${selectedProgramme?.title || ""}`}
        open={interestsModalOpen} onCancel={() => setInterestsModalOpen(false)} footer={null}
        width={900}
      >
        <Table 
          rowKey="id" 
          loading={interestsLoading} 
          columns={interestColumns} 
          dataSource={interestsData} 
          pagination={{ pageSize: 5 }} 
        />
      </Modal>
    </main>
  );
}

export default ProgrammesPage;
