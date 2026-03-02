'use client';

import React from 'react';
import { ZestButtonConfigProvider } from 'jattac.libs.web.zest-button';
import { ZestTextboxConfigProvider } from 'jattac.libs.web.zest-textbox';
import { useTheme } from '../ThemeProvider';

export function ZestUIProvider({ children }: { children: React.ReactNode }) {
  const { theme } = useTheme();

  const buttonConfig = {
    defaultProps: {
      buttonStyle: 'solid' as const,
      visualOptions: {
        size: 'md' as const,
      }
    },
    semanticTypeDefaults: {
      primary: {
        buttonStyle: 'solid' as const,
        visualOptions: {
          variant: 'standard' as const,
        }
      },
      secondary: {
        buttonStyle: 'outline' as const,
        visualOptions: {
          variant: 'standard' as const,
        }
      },
      upload: {
        buttonStyle: 'solid' as const,
        visualOptions: {
          variant: 'success' as const,
        }
      }
    }
  };

  const textboxConfig = {
    theme: theme as 'light' | 'dark',
    stretch: true,
    zSize: 'md' as const,
    animatedCounter: true,
    showProgressBar: true,
    helperTextPositioning: 'reserved' as const,
  };

  return (
    <ZestButtonConfigProvider config={buttonConfig}>
      <ZestTextboxConfigProvider value={textboxConfig}>
        {children}
      </ZestTextboxConfigProvider>
    </ZestButtonConfigProvider>
  );
}
