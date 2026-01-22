import { apiGet } from "./api.ts";
import type { ExpressionDto } from "./dto/expression-dto.ts";

export const getConfig = async () => {
  return await apiGet<ExpressionDto>("/config/");
};
