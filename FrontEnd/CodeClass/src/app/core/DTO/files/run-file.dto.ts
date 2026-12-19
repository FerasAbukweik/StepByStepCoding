import { ProgrammingLanguage } from '../../enums/programming-language';

export interface RunFileDTO {
  language: ProgrammingLanguage;
  fileName: string;
  code: string;
  stdin: string;
}
