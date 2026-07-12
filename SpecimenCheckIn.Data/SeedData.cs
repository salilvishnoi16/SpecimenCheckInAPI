using SpecimenCheckIn.Data.DBContext;
using SpecimenCheckIn.Data.Entities;

namespace SpecimenCheckIn.Data
{
    public static class SeedData
    {
        public static void EnsureSeeded(ApplicationDbContext context)
        {
            if (context.Labs.Any())
            {
                return;
            }

            var labA = new Lab { Name = "Central Lab" };
            var labB = new Lab { Name = "Bay City Diagnostics" };
            context.Labs.AddRange(labA, labB);
            context.SaveChanges();

            var baseDay = new DateTime(2026, 5, 26, 10, 48, 0, DateTimeKind.Utc);
            var techName = "Lab Tech 1";

            Specimen S(string code, string patient, string site, string provider,
                       SpecimenStatus status = SpecimenStatus.Pending,
                       DateTime? receivedAt = null)
                => new()
                {
                    Code = code,
                    Patient = patient,
                    Site = site,
                    Provider = provider,
                    Status = status,
                    ReceivedBy = status == SpecimenStatus.Received ? techName : null,
                    ReceivedAt = status == SpecimenStatus.Received
                        ? (receivedAt ?? baseDay.AddMinutes(14))
                        : null
                };

            var mfCurrent = new Manifest
            {
                LabId = labA.Id,
                Code = "MF-2026-0042",
                Status = ManifestStatus.Open,
                SentAt = baseDay,
                Clinic = "Riverside Clinic",
                Bay = "Bay 2",
                Sender = "Khush Arya",
                Specimens = new List<Specimen>
                {
                    S("SP-2026-A0041", "Sarah Lin",   "Right cheek",   "Dr. Patel", SpecimenStatus.Received, baseDay.AddMinutes(14)),
                    S("SP-2026-A0042", "Sarah Lin",   "Left cheek",    "Dr. Patel", SpecimenStatus.Received, baseDay.AddMinutes(14)),
                    S("SP-2026-A0043", "Marcus Reed", "Back, upper",   "Dr. Chen",  SpecimenStatus.Received, baseDay.AddMinutes(15)),
                    S("SP-2026-A0044", "Marcus Reed", "Right shoulder","Dr. Chen",  SpecimenStatus.Received, baseDay.AddMinutes(-160)),
                    S("SP-2026-A0045", "Priya Shah",  "Scalp",         "Dr. Reed",  SpecimenStatus.Received, baseDay.AddMinutes(16)),
                    S("SP-2026-A0046", "Tom Alvarez", "Left forearm",  "Dr. Patel", SpecimenStatus.Received, baseDay.AddMinutes(16)),
                    S("SP-2026-A0047", "Jane Doe",    "Left forearm",  "Dr. Patel", SpecimenStatus.Received, baseDay.AddMinutes(17))
                }
            };

            var mfOlder = new Manifest
            {
                LabId = labA.Id,
                Code = "MF-2026-0040",
                Status = ManifestStatus.Closed,
                SentAt = baseDay.AddDays(-2),
                Clinic = "Riverside Clinic",
                Bay = "Bay 2",
                Sender = "Khush Arya",
                Specimens = Enumerable.Range(1, 18).Select(i =>
                    S($"SP-2026-B{i:D4}", $"Patient {i}", "Left forearm", "Dr. Patel",
                        SpecimenStatus.Received, baseDay.AddDays(-2).AddMinutes(i))).ToList()
            };

            var mfDisc = new Manifest
            {
                LabId = labA.Id,
                Code = "MF-2026-0039",
                Status = ManifestStatus.ClosedWithDiscrepancy,
                SentAt = baseDay.AddDays(-3),
                Clinic = "Northgate Derm",
                Bay = "Bay 1",
                Sender = "Anita Rao",
                Specimens = new List<Specimen>
                {
                    S("SP-2026-C0001", "Amir Khan",   "Right cheek",  "Dr. Reed",  SpecimenStatus.Received, baseDay.AddDays(-3)),
                    S("SP-2026-C0002", "Amir Khan",   "Left cheek",   "Dr. Reed",  SpecimenStatus.Received, baseDay.AddDays(-3)),
                    S("SP-2026-C0003", "Leah Park",   "Scalp",        "Dr. Chen",  SpecimenStatus.Received, baseDay.AddDays(-3)),
                    S("SP-2026-C0004", "Leah Park",   "Neck",         "Dr. Chen",  SpecimenStatus.Received, baseDay.AddDays(-3)),
                    S("SP-2026-C0005", "Sam O'Neil",  "Right shoulder","Dr. Patel",SpecimenStatus.Received, baseDay.AddDays(-3)),
                    S("SP-2026-C0006", "Sam O'Neil",  "Left shoulder","Dr. Patel", SpecimenStatus.Received, baseDay.AddDays(-3)),
                    S("SP-2026-C0007", "Nia Brooks",  "Back, upper",  "Dr. Patel", SpecimenStatus.Received, baseDay.AddDays(-3)),
                    S("SP-2026-C0008", "Nia Brooks",  "Back, lower",  "Dr. Patel", SpecimenStatus.Received, baseDay.AddDays(-3)),
                    S("SP-2026-C0009", "Ella Ford",   "Left forearm", "Dr. Reed",  SpecimenStatus.Flagged)
                }
            };

            var mfNew = new Manifest
            {
                LabId = labA.Id,
                Code = "MF-2026-0043",
                Status = ManifestStatus.Open,
                SentAt = baseDay.AddHours(3),
                Clinic = "Riverside Clinic",
                Bay = "Bay 3",
                Sender = "Khush Arya",
                Specimens = new List<Specimen>
                {
                    S("SP-2026-D0001", "Ravi Kumar",  "Right cheek",  "Dr. Patel"),
                    S("SP-2026-D0002", "Ravi Kumar",  "Left cheek",   "Dr. Patel"),
                    S("SP-2026-D0003", "Wei Chen",    "Scalp",        "Dr. Chen"),
                    S("SP-2026-D0004", "Wei Chen",    "Neck",         "Dr. Chen")
                }
            };

            var mfLabB = new Manifest
            {
                LabId = labB.Id,
                Code = "MF-2026-9001",
                Status = ManifestStatus.Open,
                SentAt = baseDay,
                Clinic = "Harbor Dermatology",
                Bay = "Bay 1",
                Sender = "Marco Diaz",
                Specimens = new List<Specimen>
                {
                    S("SP-2026-Z0001", "Alex Turner", "Right cheek",  "Dr. Wu"),
                    S("SP-2026-Z0002", "Priya Nair",  "Left forearm", "Dr. Wu",
                        SpecimenStatus.Received, baseDay.AddMinutes(10))
                }
            };

            context.Manifests.AddRange(mfCurrent, mfOlder, mfDisc, mfNew, mfLabB);
            context.SaveChanges();

            var flagged = mfDisc.Specimens.First(s => s.Status == SpecimenStatus.Flagged);
            context.Discrepancies.Add(new Discrepancy
            {
                ManifestId = mfDisc.Id,
                SpecimenId = flagged.Id,
                Type = DiscrepancyType.Missing,
                Status = DiscrepancyStatus.Open
            });

            context.SaveChanges();
        }
    }
}
