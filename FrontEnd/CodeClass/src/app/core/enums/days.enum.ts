export enum DaysEnum {
  Sunday = 0,
  Monday = 1,
  Tuesday = 2,
  Wednesday = 3,
  Thursday = 4,
  Friday = 5,
  Saturday = 6,
}

export const DAYS_OPTIONS: ReadonlyArray<{ value: DaysEnum; short: string; label: string }> = [
  { value: DaysEnum.Sunday, short: 'Sun', label: 'Sunday' },
  { value: DaysEnum.Monday, short: 'Mon', label: 'Monday' },
  { value: DaysEnum.Tuesday, short: 'Tue', label: 'Tuesday' },
  { value: DaysEnum.Wednesday, short: 'Wed', label: 'Wednesday' },
  { value: DaysEnum.Thursday, short: 'Thu', label: 'Thursday' },
  { value: DaysEnum.Friday, short: 'Fri', label: 'Friday' },
  { value: DaysEnum.Saturday, short: 'Sat', label: 'Saturday' },
];

const SHORT_BY_DAY = new Map(DAYS_OPTIONS.map((option) => [option.value, option.short]));

export function formatDays(days: readonly DaysEnum[] | null | undefined): string {
  if (!days?.length) return '';
  return [...days]
    .sort((a, b) => a - b)
    .map((day) => SHORT_BY_DAY.get(day) ?? '')
    .filter(Boolean)
    .join(', ');
}

export function formatTimeOnly(time: string | null | undefined): string {
  if (!time) return '';
  const match = /^(\d{2}):(\d{2})/.exec(time);
  if (!match) return time;
  const hours = Number(match[1]);
  const minutes = match[2];
  const period = hours >= 12 ? 'PM' : 'AM';
  const displayHour = hours % 12 || 12;
  return `${displayHour}:${minutes} ${period}`;
}
