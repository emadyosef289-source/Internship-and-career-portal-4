USE InternshipCareerDB;
GO

DECLARE @CompanyId INT;

SELECT TOP (1) @CompanyId = CompanyId
FROM CompanyProfiles
WHERE Name = 'Tech Solutions' AND VerificationStatus = 'Verified';

IF @CompanyId IS NULL
BEGIN
    INSERT INTO CompanyProfiles (Name, Description, Website, Contact, VerificationStatus)
    VALUES ('Tech Solutions', 'Software Development Company', 'https://example.com', 'contact@example.com', 'Verified');
    SET @CompanyId = SCOPE_IDENTITY();
END;

IF NOT EXISTS (SELECT 1 FROM InternshipListings WHERE CompanyId = @CompanyId AND Title = 'Software Developer Intern')
BEGIN
    INSERT INTO InternshipListings
    (CompanyId, Title, Description, Location, Eligibility, Skills, JobType, StartDate, EndDate, Deadline, Status)
    VALUES (@CompanyId, 'Software Developer Intern', 'Software Development Training', 'Cairo', 'University Students', 'C#, SQL', 'Full-time', DATEADD(day, 30, GETDATE()), DATEADD(day, 90, GETDATE()), DATEADD(day, 20, GETDATE()), 'Open');
END;

IF NOT EXISTS (SELECT 1 FROM InternshipListings WHERE CompanyId = @CompanyId AND Title = 'Web Developer Intern')
BEGIN
    INSERT INTO InternshipListings
    (CompanyId, Title, Description, Location, Eligibility, Skills, JobType, StartDate, EndDate, Deadline, Status)
    VALUES (@CompanyId, 'Web Developer Intern', 'Website Development Training', 'Giza', 'University Students', 'HTML, CSS', 'Part-time', DATEADD(day, 30, GETDATE()), DATEADD(day, 90, GETDATE()), DATEADD(day, 20, GETDATE()), 'Open');
END;
