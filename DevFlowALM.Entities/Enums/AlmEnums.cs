namespace DevFlowALM.Entities.Enums;

// ============================================================================
// TẬP HỢP CÁC KIỂU LIỆT KÊ (ENUM) ĐỊNH NGHĨA MÁY TRẠNG THÁI & PHÂN LOẠI NGHIỆP VỤ
// EF Core lưu các Enum này xuống MySQL dưới dạng kiểu số nguyên (int) giúp tối ưu
// bộ nhớ và truy vấn, đồng thời tầng C# được kiểm tra kiểu mạnh (Type-Safe).
// ============================================================================

/// <summary>
/// Vòng đời trạng thái của một Dự án phần mềm (Project)
/// </summary>
public enum ProjectStatus
{
    Planning = 0,   // Đang lập kế hoạch, chưa triển khai chính thức
    Active = 1,     // Đang vận hành (cho phép lập Sprint, ghi WorkLog và Deploy)
    OnHold = 2,     // Tạm dừng (chặn ghi nhận thêm chi phí WorkLog mới theo BR-08)
    Completed = 3   // Đã nghiệm thu hoàn tất (khóa ghi nhận chi phí mới)
}

/// <summary>
/// Vai trò chuyên môn của Nhân sự Kỹ thuật (Developer) trong đội ngũ dự án IT/CSE
/// </summary>
public enum DevRole
{
    BackendDev = 0,      // Lập trình viên Backend (API, Database, Microservices)
    FrontendDev = 1,     // Lập trình viên Frontend / Desktop UI
    FullstackDev = 2,    // Lập trình viên Fullstack
    QAEngineer = 3,      // Kỹ sư Kiểm thử (Manual / Automation QA)
    DevOpsEngineer = 4,  // Kỹ sư Hạ tầng CI/CD, Docker, Kubernetes, Deploy/Rollback
    TechLead = 5         // Trưởng nhóm Kỹ thuật (Kiến trúc, Code Review, Phân bổ)
}

/// <summary>
/// Phân loại hạng mục công việc (WorkItem) trong Product Backlog
/// </summary>
public enum WorkItemType
{
    Feature = 0,    // Tính năng nghiệp vụ mới
    Bug = 1,        // Lỗi phần mềm phát sinh cần khắc phục
    TechDebt = 2,   // Nợ kỹ thuật (tối ưu hiệu năng, refactor, viết load test...)
    Hotfix = 3      // Bản vá khẩn cấp trên Production (được phép bật cờ Hotfix Bypass ở BR-11)
}

/// <summary>
/// Mức độ ưu tiên xử lý hạng mục (dùng để sắp xếp giảm dần trong truy vấn LINQ và tô màu UI)
/// </summary>
public enum PriorityLevel
{
    Low = 0,        // Thấp
    Medium = 1,     // Trung bình
    High = 2,       // Cao (tô màu cam trên DataGridView)
    Critical = 3    // Nghiêm trọng / Khẩn cấp (tô màu đỏ đậm trên DataGridView)
}

/// <summary>
/// Máy trạng thái (State Machine) vòng đời WorkItem — kiểm soát chặt ở tầng BUS (BR-07):
/// Backlog -> Todo -> InProgress -> CodeReview -> QAVerify -> Done -> Released
/// (Nếu Code Review hoặc QA phát hiện lỗi -> trả về InProgress; nếu Rollback Release -> trả về QAVerify)
/// </summary>
public enum WorkItemStatus
{
    Backlog = 0,    // Đang nằm trong Product Backlog (chưa đưa vào Sprint, SprintId == null)
    Todo = 1,       // Đã phân bổ vào Sprint & gán Developer, sẵn sàng thực hiện
    InProgress = 2, // Developer đang code (tự động chuyển từ Todo -> InProgress khi ghi WorkLog - BR-09)
    CodeReview = 3, // Đã mở Pull Request chờ TechLead review mã nguồn
    QAVerify = 4,   // Đã merge code, chờ QA kiểm thử xác minh
    Done = 5,       // QA nghiệm thu đạt chuẩn, đủ điều kiện đóng gói Release (BR-10)
    Released = 6    // Đã đóng gói vào một ReleasePackage (khóa chỉnh sửa nội dung)
}

/// <summary>
/// Trạng thái chu kỳ phát triển Scrum (Sprint) — mỗi dự án chỉ tối đa 1 Sprint Active (BR-06)
/// </summary>
public enum SprintStatus
{
    Planned = 0,    // Đang lên kế hoạch (có thể gán Backlog hoặc làm đích Rollover)
    Active = 1,     // Đang chạy hiện hành (có thể đóng Sprint & kích hoạt Rollover)
    Closed = 2      // Đã kết thúc (khóa chỉnh sửa Capacity và không nhận thêm Task mới)
}

/// <summary>
/// Phân tầng môi trường Máy chủ triển khai theo chuẩn DevOps CI/CD
/// </summary>
public enum EnvironmentTier
{
    Development = 0, // Môi trường phát triển nội bộ cho Developer
    Staging = 1,     // Môi trường kiểm thử tiền sản xuất (bắt buộc pass trước khi lên Production - BR-11)
    UAT = 2,         // Môi trường khách hàng nghiệm thu (User Acceptance Testing)
    Production = 3   // Môi trường vận hành thật phục vụ người dùng cuối
}

/// <summary>
/// Tình trạng sức khỏe hiện tại của môi trường Máy chủ (dùng đổi màu trạng thái trên thẻ Server UI)
/// </summary>
public enum ServerHealthStatus
{
    Healthy = 0,    // Đang hoạt động ổn định (màu xanh lá)
    Deploying = 1,  // Đang trong tiến trình triển khai
    Degraded = 2,   // Hiệu năng suy giảm / cảnh báo
    RolledBack = 3  // Vừa thực hiện hoàn tác khẩn cấp về phiên bản trước (màu vàng cam cảnh báo)
}

/// <summary>
/// Vòng đời gói phát hành phiên bản phần mềm (ReleasePackage)
/// </summary>
public enum ReleaseStatus
{
    Draft = 0,           // Mới đóng gói từ các Task Done, chưa triển khai lên Staging/Prod
    StagingDeployed = 1, // Đã triển khai thành công lên Staging (đạt Quality Gate BR-11)
    ProductionLive = 2,  // Đang chạy trực tiếp trên Production
    Deprecated = 3,      // Phiên bản Production cũ đã được thay thế bởi bản mới hơn
    RolledBack = 4       // Phiên bản gặp sự cố đã bị hoàn tác (bị chặn không cho deploy lại)
}

/// <summary>
/// Loại hành động ghi trong nhật ký triển khai DeploymentRecord
/// </summary>
public enum DeploymentAction
{
    Deploy = 0,     // Triển khai phiên bản mới lên môi trường Server
    Rollback = 1    // Hoàn tác khẩn cấp Server về phiên bản ổn định liền trước (BR-12)
}

/// <summary>
/// Kết quả thực thi một lệnh triển khai / hoàn tác
/// </summary>
public enum DeploymentResult
{
    Success = 0,    // Thành công
    Failed = 1      // Thất bại
}
