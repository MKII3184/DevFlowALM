namespace DevFlowALM.Entities.Enums;

/// <summary>Trạng thái vòng đời của Dự án</summary>
public enum ProjectStatus
{
    Active = 0,
    Completed = 1,
    OnHold = 2
}

/// <summary>Vai trò chuyên môn của Developer</summary>
public enum DevRole
{
    TechLead = 0,
    BackendDev = 1,
    FrontendDev = 2,
    QAEngineer = 3,
    DevOps = 4
}

/// <summary>Loại hạng mục công việc</summary>
public enum WorkItemType
{
    Feature = 0,
    Bug = 1
}

/// <summary>Mức độ ưu tiên công việc</summary>
public enum PriorityLevel
{
    Low = 0,
    Medium = 1,
    High = 2,
    Critical = 3
}

/// <summary>Luồng trạng thái Kanban rút gọn, dễ hiểu</summary>
public enum WorkItemStatus
{
    Backlog = 0,
    Todo = 1,
    InProgress = 2,
    Done = 3,
    Released = 4
}

/// <summary>Trạng thái chu kỳ Sprint</summary>
public enum SprintStatus
{
    Planned = 0,
    Active = 1,
    Closed = 2
}

/// <summary>Trạng thái bản phát hành (gộp luôn môi trường Staging / Production để bỏ 2 bảng phụ)</summary>
public enum ReleaseStatus
{
    Draft = 0,
    Staging = 1,
    Production = 2,
    RolledBack = 3
}
