import type { ExpressionDto } from "../../api/dto/expression-dto";
import { ExpressionNodeEditor } from "./expression-node-editor.tsx";
import { useState } from "react";
import type { TypeInfoDto } from "../../api/dto/type-info-dto.ts";
import {
  createNodeInfo,
  getTypeByExpressionName,
} from "../../services/expression-service.ts";

type Props = { expression: ExpressionDto; types: TypeInfoDto[] };

export function ExpressionEditor({ expression, types }: Props) {
  // Ensure the root element is a list. A list element as root is useful, so you can add new expressions easier.
  if (expression) {
    if (!Array.isArray(expression)) {
      expression = [expression];
    }
  }

  const targetType = getTypeByExpressionName(types, "$List");

  // Builds the expression node
  const [node, setNode] = useState(
    createNodeInfo(types, expression, targetType?.typeName, undefined),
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
