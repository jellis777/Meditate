export type ScriptureVerse = {
  verseNumber: number;
  referenceLabel: string;
  text: string;
};

export type PassageText = {
  referenceLabel: string;
  verses: ScriptureVerse[];
};

export type TodayScripture = {
  biblePlanName: string;
  currentDayNumber: number;
  title: string;
  theme: string | null;
  passages: PassageText[];
};
