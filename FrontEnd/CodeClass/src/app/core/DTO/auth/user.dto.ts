import { UserRole } from '../../enums/user-role';

export interface UserDTO {
  id: string;
  fileId: string;
  fullName: string;
  email: string;
  studentId: string;
  role: UserRole;
}
