import type { LucideIcon, LucideProps } from 'lucide-react'

const CircusTent: LucideIcon = ({
                                    size = 24,
                                    color = 'currentColor',
                                    strokeWidth = 2,
                                    ...props
                                }) => (
    <svg
        width={size}
        height={size}
        viewBox="0 0 24 24"
        fill="none"
        stroke={color}
        strokeWidth={strokeWidth}
        strokeLinecap="round"
        strokeLinejoin="round"
        {...props}
    >
        <path d="M3 20L12 4L21 20H3Z" />
        <path d="M12 4V20" />
        <path d="M7.5 12H16.5" />
        <path d="M9.5 20V16.5C9.5 15.1 10.6 14 12 14C13.4 14 14.5 15.1 14.5 16.5V20" />
        <path d="M12 4V2" />
        <path d="M12 2L15 3.5L12 5" />
    </svg>
)

export default CircusTent