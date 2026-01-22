import type { ExpressionNode } from "../../controller/expression-node.ts";
import { useMemo, useState } from "react";
import { Input } from "../controls/input.tsx";
import { Toggle } from "../controls/toggle.tsx";
import { Select } from "../controls/select.tsx";
import { Button } from "../controls/button.tsx";
import { ChevronRight, Minus, Plus, Settings } from "lucide-react";

type Props = {
  node: ExpressionNode;
};

export function ExpressionNodeEditor({ node }: Props) {
  /**
   * Gets and sets if the node's children are expanded.
   */
  const [expanded, setExpanded] = useState(false);

  /**
   * Returns if this node is a list.
   */
  const isList = useMemo(() => node.isList, [node]);

  /**
   * Returns if this node is a list element.
   */
  const isListItem = useMemo(() => node.parent?.isList, [node]);

  /**
   * Returns if this node can change its type and the settings button should be visible.
   */
  const canChangeType = useMemo(() => node.targetType?.isObject, [node]);

  /**
   * Returns if this node has a visible expand button.
   */
  const isExpandable = useMemo(
    () => node.type?.isObject && node.value !== null,
    [node],
  );

  /**
   * Returns if this node is visualized by an input field.
   */
  const isInput = useMemo(
    () =>
      node.type?.isNative &&
      node.type?.typeName !== "System.Boolean" &&
      node.value !== null,
    [node],
  );

  /**
   * Returns if this node is visualized by an input field.
   */
  const isCheckbox = useMemo(
    () =>
      node.type?.isNative &&
      node.type?.typeName === "System.Boolean" &&
      node.value !== null,
    [node],
  );

  /**
   * Returns if this node is set to null.
   */
  const isNull = useMemo(() => node.value === null, [node]);

  /**
   * Returns if this node is visualized by a drop-down box.
   */
  const isEnum = useMemo(
    () => node.type?.isEnum && node.value !== null,
    [node],
  );

  return (
    <div className="expression-root" data-expanded={expanded}>
      <div className="expression-header">
        {isExpandable && (
          <div
            className="expression-expand-icon"
            onClick={() => setExpanded((expanded) => !expanded)}
          >
            <ChevronRight />
          </div>
        )}

        <div className="expression-title">{node.name}</div>

        {isList && (
          <Button>
            <Plus />
          </Button>
        )}

        {isListItem && (
          <Button>
            <Minus />
          </Button>
        )}

        {canChangeType && (
          <Button>
            <Settings />
          </Button>
        )}
      </div>

      <div className="expression-content">
        {isNull && <Input placeholder="(null)" disabled={true} />}

        {isEnum && (
          <Select value={node.value}>
            {node.targetType?.values &&
              node.targetType.values.map((option) => (
                <option value={option}>{option}</option>
              ))}
          </Select>
        )}

        {isInput && <Input value={node.value} disabled={true} />}

        {isCheckbox && <Toggle checked={node.value} />}
      </div>

      {node.children && (
        <div className="expression-children">
          {node.children.map((child) => (
            <ExpressionNodeEditor node={child} />
          ))}
        </div>
      )}
    </div>
  );
}
