/** The page that follows everything loaded so far. */
export function nextPage(loadedCount: number, pageSize: number): number {
  return Math.floor(loadedCount / pageSize) + 1;
}
