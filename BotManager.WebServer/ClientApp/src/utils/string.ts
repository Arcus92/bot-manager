/**
 * Returns the position index of the next separator found in the given text.
 * @param text The text to find the separators.
 * @param separators The list of possible separators.
 */
export const indexOfMany = (text: string, separators: string[]): number => {
  let minIndex = -1;

  for (const separator of separators) {
    const index = text.indexOf(separator);
    if (index < 0) continue;
    if (minIndex < 0 || index < minIndex) {
      minIndex = index;
    }
  }

  return minIndex;
};
