using EquipmentBorrowing.Domain;

namespace EquipmentBorrowing.Tests.Fixtures;

public static class Lab6FixtureData
{
    // Fixed reference date D so D-9, D-8, D-7, D-2, D-1, and D+2 never shift
    public static readonly DateTime AnchorDateD =
        DateTime.SpecifyKind(new DateTime(2026, 12, 1, 0, 0, 0), DateTimeKind.Utc);

    public static DateTime DaysFromD(int offsetDays) => AnchorDateD.AddDays(offsetDays);

    public static List<Student> CreateStudents() =>
    [
        new Student(1, "ST-100", "Ada", "ada@example.test", isAllowedToBorrow: true),
        new Student(2, "ST-200", "Ben", "ben@example.test", isAllowedToBorrow: false),
        new Student(3, "ST-300", "Cara", "cara@example.test", isAllowedToBorrow: true),
        new Student(4, "ST-400", "Dani", "dani@example.test", isAllowedToBorrow: true)
    ];

    public static List<Equipment> CreateEquipment() =>
    [
        // E1: EQ-001 Camera unavailable, S1 active, borrowed D-9, expected D-1
        new Equipment(1, "EQ-001", "Camera", "Test camera", isAvailable: false),
        // E2: EQ-002 Laptop available
        new Equipment(2, "EQ-002", "Laptop", "Test laptop", isAvailable: true),
        // E3: EQ-003 Projector available, S1 returned D-2 (borrowed D-8, expected D+2)
        new Equipment(3, "EQ-003", "Projector", "Test projector", isAvailable: true),
        // E4: EQ-004 Tablet unavailable, S3 active, borrowed D-7, expected D+2
        new Equipment(4, "EQ-004", "Tablet", "Test tablet", isAvailable: false),
        // E5: EQ-005 Microphone unavailable, S3 active, borrowed D-7, expected D+2
        new Equipment(5, "EQ-005", "Microphone", "Test microphone", isAvailable: false),
        // E6: EQ-006 Tripod available
        new Equipment(6, "EQ-006", "Tripod", "Test tripod", isAvailable: true),
        // E7: EQ-007 Speaker available
        new Equipment(7, "EQ-007", "Speaker", "Test speaker", isAvailable: true)
    ];

    public static List<Borrowing> CreateBorrowings()
    {
        var e1Borrowing = new Borrowing(
            id: 1,
            studentId: 1,
            equipmentId: 1,
            dateBorrowed: DaysFromD(-9),
            expectedReturnDate: DaysFromD(-1));

        var e3Borrowing = new Borrowing(
            id: 2,
            studentId: 1,
            equipmentId: 3,
            dateBorrowed: DaysFromD(-8),
            expectedReturnDate: DaysFromD(2));
        e3Borrowing.MarkAsReturned(DaysFromD(-2));

        var e4Borrowing = new Borrowing(
            id: 3,
            studentId: 3,
            equipmentId: 4,
            dateBorrowed: DaysFromD(-7),
            expectedReturnDate: DaysFromD(2));

        var e5Borrowing = new Borrowing(
            id: 4,
            studentId: 3,
            equipmentId: 5,
            dateBorrowed: DaysFromD(-7),
            expectedReturnDate: DaysFromD(2));

        return [e1Borrowing, e3Borrowing, e4Borrowing, e5Borrowing];
    }
}