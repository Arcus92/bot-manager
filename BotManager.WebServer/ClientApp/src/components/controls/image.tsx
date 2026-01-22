import { type ImgHTMLAttributes, useMemo } from "react";

type ImageFormat = "crop-160x160" | "crop-640x360" | "crop-640x800";

type Props = ImgHTMLAttributes<HTMLImageElement> & {
  templateUrl: string;
  format: ImageFormat;
};

export function Image({ templateUrl, format, alt, ...rest }: Props) {
  const src = useMemo(
    () => templateUrl.replace("<format>", format),
    [templateUrl, format],
  );

  return <>{src && <img src={src} alt={alt} {...rest} />}</>;
}
