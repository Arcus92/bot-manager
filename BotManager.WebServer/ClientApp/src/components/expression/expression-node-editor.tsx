import { useMemo, useState } from "react";
import { Input } from "../controls/input.tsx";
import { Toggle } from "../controls/toggle.tsx";
import { Select } from "../controls/select.tsx";
import { Button } from "../controls/button.tsx";
import { ChevronRight, Minus, Plus, Settings } from "lucide-react";
import type { TypeInfoDto } from "../../api/dto/type-info-dto.ts";
import type { ExpressionNode } from "../../types/expression-node.ts";
import {
  createDefaultFromType,
  createNodeInfo,
  getAssignableTypes,
  getAssignableTypesForProperty,
  getDisplayTextFromValue,
  getListElementType,
} from "../../services/expression-service.ts";

type Props = {
  node: ExpressionNode;
  onChange: (node: ExpressionNode) => void;
  onRemove?: () => void;
  types: TypeInfoDto[];
  level: number;
};

export function ExpressionNodeEditor({
  node,
  onChange,
  onRemove,
  types,
  level,
}: Props) {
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

  const hasContent = useMemo(
    () => isNull || isEnum || isInput || isCheckbox,
    [isNull, isEnum, isInput, isCheckbox],
  );

  /**
   * Returns the input type for the given node.
   */
  const inputType = useMemo(() => {
    switch (node.type?.typeName) {
      case "System.String":
        return "text";
      case "System.Int32":
      case "System.UInt32":
      case "System.Int64":
      case "System.UInt64":
        return "number";
    }
    return "text";
  }, [node]);

  /**
   * Changes the value of this node.
   * @param value The value to set.
   */
  const onChangeValue = (value: unknown) => {
    onChange({ ...node, value });
  };

  /**
   * Changes a node expression in the children list.
   * @param value The node expression to set / update.
   * @param index The index in the children list.
   */
  const onChangeChildren = (value: ExpressionNode, index: number) => {
    const children = node.children ?? [];

    children[index] = value;

    onChange({ ...node, children });
  };

  /**
   * Adds a new node to the children list.
   * @param value The expression to add.
   */
  const onAddChild = (value: ExpressionNode) => {
    const children = node.children ?? [];

    children.push(value);

    onChange({ ...node, children });
  };

  /**
   * Removes a node from the children list.
   * @param index The expression index to remove.
   */
  const onRemoveChild = (index: number) => {
    const children = node.children ?? [];

    children.splice(index, 1);

    onChange({ ...node, children });
  };

  /**
   * Creates and adds a new node to the given list.
   */
  const onAddNodeClicked = () => {
    if (!node.type) return;

    const elementType = getListElementType(types, node.type);

    // TODO: Select type

    const instance = createDefaultFromType(types, elementType);
    const child = createNodeInfo(types, instance, elementType?.typeName, node);
    onAddChild(child);
  };

  /**
   * Removes the node from the parent list.
   */
  const onRemoveNodeClicked = () => {
    if (!onRemove) return;
    onRemove();
  };

  /**
   * Changes the type of node by replacing it.
   */
  const onChangeTypeClicked = () => {
    if (!types || !node.targetType) return;

    let assignableTypes: TypeInfoDto[];
    if (node.property) {
      assignableTypes = getAssignableTypesForProperty(types, node.property);
    } else {
      assignableTypes = getAssignableTypes(types, node.targetType);
    }

    // TODO: Select type
    console.log("assignableTypes", assignableTypes);
  };

  return (
    <div
      className="expression-root"
      data-expanded={expanded}
      data-level={level}
    >
      <div className="expression-header">
        <div className="expression-expand-icon-area">
          {isExpandable && (
            <div
              className="expression-expand-icon"
              onClick={() => setExpanded((expanded) => !expanded)}
            >
              <ChevronRight />
            </div>
          )}
        </div>

        <div className="expression-title">
          {node.name}
          {node.property && node.type?.expressionName && (
            <span className="subtitle">({node.type?.expressionName})</span>
          )}
          {isExpandable && !expanded && (
            <span className="subtitle">
              {getDisplayTextFromValue(types, node.value, node.type)}
            </span>
          )}
        </div>
        {isList && (
          <Button onClick={onAddNodeClicked}>
            <Plus />
          </Button>
        )}

        {isListItem && (
          <Button onClick={onRemoveNodeClicked}>
            <Minus />
          </Button>
        )}

        {canChangeType && (
          <Button onClick={onChangeTypeClicked}>
            <Settings />
          </Button>
        )}
      </div>

      {hasContent && (
        <div className="expression-content">
          {isNull && <Input placeholder="(null)" disabled={true} />}

          {isEnum && (
            <Select
              value={node.value}
              onChange={(e) => onChangeValue(e.target.value)}
            >
              {node.targetType?.values &&
                node.targetType.values.map((option) => (
                  <option key={option} value={option}>
                    {option}
                  </option>
                ))}
            </Select>
          )}

          {isInput && (
            <Input
              value={node.value}
              type={inputType}
              onChange={(e) => onChangeValue(e.target.value)}
            />
          )}

          {isCheckbox && (
            <Toggle
              checked={node.value}
              onChange={(e) => onChangeValue(e.target.checked)}
            />
          )}
        </div>
      )}

      {node.children && (
        <div className="expression-children">
          {node.children.map((child, index) => (
            <ExpressionNodeEditor
              key={index}
              node={child}
              onChange={(value) => onChangeChildren(value, index)}
              onRemove={() => onRemoveChild(index)}
              types={types}
              level={level + 1}
            />
          ))}
        </div>
      )}
    </div>
  );
}
