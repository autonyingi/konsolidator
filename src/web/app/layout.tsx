import type { Metadata } from "next";
import "./globals.css";
import { ThemeProvider } from "./ThemeProvider";
import { ZestUIProvider } from "./components/ZestUIProvider";
import { Toaster } from "react-hot-toast";

export const metadata: Metadata = {
  title: "Konsolidator | Dashboard",
  description: "Delightful Data Migration & Transformation",
};

export default function RootLayout({
  children,
}: Readonly<{
  children: React.ReactNode;
}>) {
  return (
    <html lang="en">
      <body>
        <ThemeProvider>
          <ZestUIProvider>
            {children}
            <Toaster position="bottom-right" />
          </ZestUIProvider>
        </ThemeProvider>
      </body>
    </html>
  );
}
