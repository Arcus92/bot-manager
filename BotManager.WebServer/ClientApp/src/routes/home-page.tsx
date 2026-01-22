import { useTranslation } from "react-i18next";
import { useEffect, useState } from "react";
import { TitlePositionPage, useTitle } from "../components/title/use-title.tsx";
import { getConfig } from "../api/config.ts";
import type { ExpressionDto } from "../api/dto/expression-dto.ts";
import { getTypeDefinitions } from "../api/types.ts";
import { ExpressionTypes } from "../controller/expression-types.ts";
import { ExpressionEditor } from "../components/expression/expression-editor.tsx";

export function HomePage() {
  const { setTitle, removeTitle } = useTitle();
  const { t } = useTranslation();

  const [expression, setExpression] = useState<ExpressionDto>();
  const [types, setTypes] = useState<ExpressionTypes>();

  // Sets the title
  useEffect(() => {
    setTitle(TitlePositionPage, t("page_home"));
    return () => {
      removeTitle(TitlePositionPage);
    };
  }, []);

  // Load config and types
  useEffect(() => {
    getConfig().then(setExpression);
    getTypeDefinitions().then((data) => setTypes(new ExpressionTypes(data)));
  }, []);

  return (
    <>
      {expression && types && (
        <ExpressionEditor expression={expression} types={types} />
      )}
    </>
  );
}
