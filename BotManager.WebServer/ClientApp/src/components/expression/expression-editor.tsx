import type { ExpressionDto } from "../../api/dto/expression-dto";
import { ExpressionTypes } from "../../controller/expression-types.ts";
import { ExpressionNodeEditor } from "./expression-node-editor.tsx";
import { useState } from "react";

type Props = { expression: ExpressionDto; types: ExpressionTypes };

export function ExpressionEditor({ expression, types }: Props) {
  // Ensure the root element is a list. A list element as root is useful, so you can add new expressions easier.
  if (expression) {
    if (!Array.isArray(expression)) {
      expression = [expression];
    }
  }

  const targetType = types.getTypeByExpressionName("$List");

  // Builds the expression node
  const [node, setNode] = useState(
    types.buildNode(expression, targetType?.typeName, undefined),
  );

  return (
    <div className="expression-editor-root">
      <ExpressionNodeEditor
        node={node}
        onChange={setNode}
        types={types}
        level={0}
      />
    </div>
  );
}
