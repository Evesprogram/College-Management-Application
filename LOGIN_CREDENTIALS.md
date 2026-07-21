# 🔐 College Management System - Login Credentials

To access the application, please use the following default credentials. These are configured in the `ImprovedSchema.sql` script.

| Role | Username | Password | Full Name |
| :--- | :--- | :--- | :--- |
| **Administrator** | `admin` | `admin123` | System Administrator |
| **Lecturer** | `lecturer` | `lecturer123` | Sample Lecturer |

---

### 📝 How to add new users:
If you need to add more users, you can run the following SQL command in your SQL Server Management Studio:

```sql
INSERT INTO Users (Username, Password, FullName, Role)
VALUES ('your_username', 'your_password', 'Your Full Name', 'Lecturer');
```
*Note: Roles must be either 'Admin' or 'Lecturer'.*

### 🚀 Getting Started:
1. Ensure your SQL Server is running.
2. Run the `ImprovedSchema.sql` script to set up the database and default users.
3. Open the application and use the credentials above to log in.
